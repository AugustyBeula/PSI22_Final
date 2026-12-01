var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlStr = masterctrl + "_" + contentholder + "_";

var cboExport;

var hid_ButtunStatus;
var txt_DtFrom;
var txt_DtTo;
var cboBranch;


function fnElements() {

    hid_ButtunStatus = document.getElementById(pageCtrlStr + "hidButtunStatus");
    cboBranch = document.getElementById(pageCtrlStr + "cboBranch");
    txt_DtFrom = document.getElementById(pageCtrlStr + "txtDateFrom");
    txt_DtTo = document.getElementById(pageCtrlStr + "txtDateTo");
    cboExport = document.getElementById(pageCtrlStr + "ddl_ExpFormat ");
}

function buttonStatus(status) {
    fnElements();
    hid_ButtunStatus.value = status;
}

function btnSearch_Click() {
  
    var strErrMsg;
    var strErrdt;
    strErrMsg = "";
    fnElements();

    if (trimAll(txt_DtFrom.value) == "")
        strErrMsg = strErrMsg + "From Date \n";

    if (trimAll(txt_DtFrom.value) == "")
        strErrMsg = strErrMsg + "To Date \n";

    if (trimAll(txt_DtFrom.value) != "" && trimAll(txt_DtTo.value) != "")
        if (fnCompareDt(txt_DtFrom.value, txt_DtTo.value) == 1)
        strErrMsg += "From date should be less than or equal to To Date\n";
    else {
        var strErrdt = fnChkFinDate(txt_DtFrom.value, "From");
        if (strErrdt != "1")
            strErrMsg += strErrdt;

        var strErrdt = fnChkFinDate(txt_DtTo.value, "To");
        if (strErrdt != "1")
            strErrMsg += strErrdt;
    }

    if (strErrMsg != "") {
        alert("Enter valid data for\n" + strErrMsg);
        return false;
    }
    buttonStatus(1);
    return true;
}

function fnExportclick() {
    fnElements();
    var strerrmsg = "";

    if (cboExport.value == "" || cboExport.value == "-1") {
        strerrmsg += "Export Type \n";
    }

    if (strerrmsg != "") {
        alert("Enter Valid Data for\n" + strerrmsg);
        return false;
    }
    else {
        Callback.PerformCallback();
        LoadingPanel.Show();
        return true;
    }
}

function fnFormatGrid() {

}
function fnGeneral() {

}