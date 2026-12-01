// JScript File

var strService = "ChatkeywordsService";
var masterctrl = "IdeatecMaster";
var contentholder = "ContentPlaceHolder1";
var ctrlstr = masterctrl + "_" + contentholder + "_";
var txt_id;
var txt_Name;
var txtkeywords;
var chk_Active;
var hid_id;
var usrctrlstr = ctrlstr + "$" + "AMDVC";
function fnservice() {
    return strService;
}

function fnElements() {

    usrctrlFormReport = document.getElementById(ctrlstr + "usrctrlFormReport_txtsearch");
    usrctrlFormReportId = document.getElementById(ctrlstr + "usrctrlFormReport_id");
    txtkeywords = document.getElementById(ctrlstr + "txtkeywords");
    chk_Active = document.getElementById(ctrlstr + "chkActive");
    hidFormReport = document.getElementById(ctrlstr + "hidFormReport");
    hidFormReportID = document.getElementById(ctrlstr + "hidFormReportID");
    hidSessionId = document.getElementById(ctrlstr + "hidSessionId");
}


function fnvalidate() {
    debugger;
    var strerrmsg = "";
    if (fnRestrictSplChars() == false)
        return false;
    fnElements();
    var strmsg=""
    if (hidFormReportID.value == "") {
        strmsg="Form/Report name \n"

    }

    if (txtkeywords.value == "") {
        strmsg = "Keywords \n"

    }

    if (strmsg != "") {
        alert("Enter Following data \n" + strmsg)
        return false;
    }
    else {
        return true;
    }
}


function CallWebMethod(methodType) {

    lblMsg = document.getElementById("lblmsg");
    lblMsg.innerText = "";

    fnElements();

    var strparam = "";

    switch (methodType) {
        case "insert":


            ModeFlag = true;
            strparam = fnconcat("ModuleID", OleDbTypeInteger, hidFormReportID.value, 1);
            strparam += fnconcat("Keywords", OleDbTypeVarChar, txtkeywords.value, 0);
            return strparam;
            break;


        case "update":

            ModeFlag = true;
            strparam = fnconcat("ModuleID", OleDbTypeInteger, hidFormReportID.value, 1);
            strparam += fnconcat("Keywords", OleDbTypeVarChar, txtkeywords.value, 0);
            return strparam;
            break;

        case "Search":
            return "../Search/Search2005.aspx?tgnm=sr_Chatkeywords";
            break;
        case "Report":
            window.open("../Reports/RP_Chatkeywords.aspx");
            break;

        case "clear":
            return hidSessionId.value;
            break;
    }
}



function fnInsert(result) {
    fnElements();
    var lblMsg = document.getElementById("lblmsg");
    if (result == -1 || result == -100) {
        if (result != "-1") {
            fnDisErr("ChatKeywords:" + result, 1, "Insertion", "Inserted", lblMsg);
            usrctrlFormReport.disabled = true
        }
        else {
            fnDisErr("ChatKeywords", result, "Insertion", "Inserted", lblMsg);
            usrctrlFormReport.disabled = true
        }
    }
    else {
        lblMsg.innerHTML = "ChatKeywords Inserted Successfully";
        usrctrlFormReport.disabled = true
        fnAddctrlSetting();
        fnPrintDisable();
    }
}



function fnUpdate(result) {
    lblMsg = document.getElementById("lblmsg");

    if (result == -1 || result == -100) {
        fnDisErr("ChatKeywords", result, "Updation", "Updated", lblMsg);
        fnusrctrl_moddelBlock();
        fnusctrl_Clear();
        usrctrlFormReport.disabled = true
    }
    else {
        if (result == "1") {
            fnDisErr("ChatKeywords", result, "Updation", "Updated", lblMsg);
            fnPrintDisable();
            fnusctrl_Clear();
            usrctrlFormReport.disabled = true
        }
        else
            lblMsg.innerText = result;
    }
}

function fnclear() {
    fnElements();
    if (ModeFlag == false) {
        usrctrlFormReport.value = "";
        usrctrlFormReportId.value = "";
        txtkeywords.value = "";
        hidFormReport.value = "";
        hidFormReportID.value = "";
        usrctrlFormReport.disabled = false;
    }
    fnusctrl_Clear();
}

function fnformReportValidate() {
    debugger;
    txt_Param = document.getElementById(ctrlstr + "usrctrlFormReport_webfnparam");
}  

function fnformReportselected() {
    debugger;
    fnElements();
    if (usrctrlFormReportId.value != null || usrctrlFormReportId.value != "") {
        hidFormReport.value = usrctrlFormReport.value;
        hidFormReportID.value = usrctrlFormReportId.value;
        var strparam = ""
        strparam = fnconcat("MuduleID", OleDbTypeBigInt, usrctrlFormReportId.value, 0);
        fnCallWS("SearchList", strparam, "GetKeywords", "AssignKeywords")
    }
}

function AssignKeywords(result) {
    debugger;
    fnElements();
    txtkeywords.value = result;
    var hidrights = document.getElementById("IdeatecMaster_ContentPlaceHolder1_AMDVC_hid_Rights")
    if (txtkeywords.value != "") {
        divadd.style.display = "none"
        
        divmod.style.display = "table-cell"
    }
    else {
        divadd.style.display = "table-cell"
        divmod.style.display = "none"

        }

 
}

function fnFormatGrid() {

    fnPrintDisable();
    var hidActiveCtrlColorReQ = document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
    if (hidActiveCtrlColorReQ.value == "1")
        fn_SetCtrlColors();
    fnload(1);
}