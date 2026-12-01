// JScript File

var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlStr = masterctrl + "_" + contentholder + "_";

var cbo_Branch;
var cbo_StockPoint;
var fillStockPoint = false;
var txt_DtAsOn;
var txt_DtFrom;
var txt_DtTo;
var hid_ButtunStatus;

function fnelement() {
    cbo_Branch = document.getElementById(pageCtrlStr + "cboBranch");
    cbo_StockPoint = document.getElementById(pageCtrlStr + "cboStockPoint");
    txt_DtFrom = document.getElementById(pageCtrlStr + "txtDtFrom");
    txt_DtTo = document.getElementById(pageCtrlStr + "txtDtTo");
    hid_ButtunStatus = document.getElementById(pageCtrlStr + "hidButtunStatus");
    cboLedgerType = document.getElementById(pageCtrlStr + "cboLedgerType");
    hidLedgerType = document.getElementById(pageCtrlStr + "hidLedgerType");
    hidSupplier = document.getElementById(pageCtrlStr + "hidSupplier");
    hidSupplierID = document.getElementById(pageCtrlStr + "hidSupplierID");
    usrctrlSupplier = document.getElementById(pageCtrlStr + "usrctrlSupplier_txtsearch");
    usrctrlsupplier_id = document.getElementById(pageCtrlStr + "usrctrlSupplier_id");
    PnlData = document.getElementById(pageCtrlStr + "PnlData");
    Pnlname = document.getElementById(pageCtrlStr + "Pnlname");
    cboSerialNoType = document.getElementById(pageCtrlStr + "cboSerialNoType");
    cboStatus = document.getElementById(pageCtrlStr + "cboStatus");
    hidFinStartDate = document.getElementById(pageCtrlStr + "hidFinStartDate");
    hidFinEndDate = document.getElementById(pageCtrlStr + "hidFinEndDate");
    cboExport = document.getElementById(pageCtrlStr + "cboExport");
}


function onShowChooserClick(s, e) {
    UpdateCustomizationWindowVisibility();
}
function grid_CustomizationWindowCloseUp(s, e) {
    UpdateButtonText();
}
function UpdateCustomizationWindowVisibility() {
    if (gv_POPendingDetails.IsCustomizationWindowVisible())
        gv_POPendingDetails.HideCustomizationWindow();
    else
        gv_POPendingDetails.ShowCustomizationWindow();
    UpdateButtonText();
}
function UpdateButtonText() {
    var text = "";
    var text = gv_POPendingDetails.IsCustomizationWindowVisible() ? "Hide" : "Show";
    text += " Customization Window";
    btShowColumnChooser.SetText(text);
}
function gv_POPendingDetails_CustomizationWindowCloseUp(s, e) {
    UpdateButtonText();
}

function fnCustomizationWindowClear(s, e) {
    gv_POPendingDetails.HideCustomizationWindow();
    UpdateButtonText();
    //    fnctrlclear();
}


function fnDtValidate() {
    fnelement();
    var strErrMsg;
    strErrMsg = "";
    if (trimAll(txt_DtAsOn.value) == "")
        strErrMsg = strErrMsg + "Date \n";
    if (strErrMsg != "") {
        alert("Validation\n" + strErrMsg);
        return false;
    }
    return true;
}

// Validating the stock register Date
function fnDtValidateSR() {
    fnelement();

    var strErrMsg;
    strErrMsg = "";
    if (trimAll(txt_DtFrom.value) == "")
        strErrMsg = strErrMsg + "Date \n";
    if (strErrMsg != "") {
        alert("Validation\n" + strErrMsg);
        return false;
    }
    return true;

}

function fnbranch() {
    fnelement();
    if (cbo_Branch.value == "-1") {
        cbo_StockPoint.disabled = true;
    }
    else {
        cbo_StockPoint.disabled = false;
        postBackHiddenField(pageCtrlStr + "Hid_postback");
    }
}
function fnstockpoint() {
    fnelement();
}

function fnresult(result) {
    fnelement();
    if (result != "") {
        var strRes = result;
        var arRes = new Array();

        arRes = strRes.split(",");
        AddItem(cbo_StockPoint, "All", "-1");


        for (var i = 0; i < arRes.length; i++) {
            var arRes2 = new Array();
            arRes2 = arRes[i].split('~');
            AddItem(cbo_StockPoint, arRes2[0], arRes2[1]);
        }

    }

    if (cbo_StockPoint.length < 3) {
        if (cbo_StockPoint.length == 2) {
            cbo_StockPoint.options[1].selected = true;
        }
    }
}

function AddItem(objListBox, strText, strId) {
    var newOpt;
    newOpt = document.createElement("OPTION");
    newOpt = new Option(strText, strId);
    newOpt.id = strId;
    objListBox.add(newOpt);
}

function RemoveAllFromlist(objListBox) {
    for (var i = objListBox.length - 1; i >= 0; i--)
        objListBox.remove(i);
}

function fnFormatGrid() {

}

function btnSearch_Click() {
    var strErrMsg;
    var strErrdt;
    strErrMsg = "";
    fnelement();

    //    if (cbo_Branch.value == "-1") {
    //        alert("Validation\n" + "Branch must be selected.");
    //        return false;
    //    }

    //        if (cbo_StockPoint.value=="-1")
    //        {
    //            alert("Validation\n" + "Stock Point must be selected.");
    //            return false;
    //        }

    if (trimAll(txt_DtFrom.value) == "")
        strErrMsg = strErrMsg + "From Date \n";

    if (trimAll(txt_DtFrom.value) == "")
        strErrMsg = strErrMsg + "To Date \n";

    if (trimAll(txt_DtFrom.value) != "" && trimAll(txt_DtTo.value) != "")
        if (fnCompareDt(txt_DtFrom.value, txt_DtTo.value) == 1)
        strErrMsg += "From date should be less than or equal to To Date\n";

    if (cboLedgerType.value != "0") {

        if (hidSupplierID.value == "") {

            strErrMsg += "Name \n";
        }
    }

    //        else
    //        {
    //            var strErrdt=fnChkFinDate(txt_DtFrom.value,"From");
    //            if(strErrdt!="1")
    //                strErrMsg += strErrdt; 
    //                
    //            var strErrdt=fnChkFinDate(txt_DtTo.value,"To");
    //            if(strErrdt!="1")
    //                strErrMsg +=strErrdt;
    //        }

    if (strErrMsg != "") {
        alert("Validation\n" + strErrMsg);
        return false;
    }
    else
    var chkIsFilter = document.getElementById(pageCtrlStr  + "chkFilters");
var PnlDateFilter = document.getElementById(pageCtrlStr + "PnlDateFilter");
var PanelDateFilter2 = document.getElementById(pageCtrlStr + "PanelDateFilter2");
var PanelDateFilter3 = document.getElementById(pageCtrlStr + "PanelDateFilter3");
var PanelDateFilter4 = document.getElementById(pageCtrlStr + "PanelDateFilter4");

    if (chkIsFilter.checked == false) {
        PnlDateFilter.style.display = "table-cell"
        PanelDateFilter2.style.display = "table-cell"
        PanelDateFilter3.style.display = "table-cell"
        PanelDateFilter4.style.display = "table-cell"  
    }
    else {
        PnlDateFilter.style.display = "none"
        PanelDateFilter2.style.display = "none"
        PanelDateFilter3.style.display = "none"
        PanelDateFilter4.style.display = "none"
    }
    chkIsFilter.checked = false;
    return true; 
}

function fnClear() {
    fnelement();
    fnCustomizationWindowClear();

    cboStatus.value = "1"
    cboSerialNoType.value = "-1"
    cboLedgerType.value = "0"

    PnlData.style.display = "none";
    Pnlname.style.display = "none";

    txt_DtFrom.value = hidFinStartDate.value;
    txt_DtTo.value = hidFinEndDate.value;

    cboExport.value = "1";
}


function fnSupplierselected() {
    fnelement();
    usrctrlSupplier = document.getElementById(pageCtrlStr + "usrctrlSupplier_txtsearch");
    usrctrlSupplier_id = document.getElementById(pageCtrlStr + "usrctrlSupplier_id");
    hidSupplier = document.getElementById(pageCtrlStr + "hidSupplier");
    hidSupplier.value = usrctrlSupplier.value;
    hidSupplierID = document.getElementById(pageCtrlStr + "hidSupplierID")
    hidSupplierID.value = usrctrlSupplier_id.value;
}

function fnDataValidate() {
    fnelement();
    var strerrmsg = "";

    if (cboLedgerType.value == "0") {
        strerrmsg = "Select For\n";
    }
    if (strerrmsg != "") {
        alert("Enter Valid Data for \n" + strerrmsg);
        return false;
    }
    else {
        if (trimAll(document.getElementById(pageCtrlStr + "usrctrlSupplier_id").value) == "" || trimAll(document.getElementById(pageCtrlStr + "usrctrlSupplier_id").value) == "0") {
            hidSupplier.value = "";
            hidSupplierID.value = "";
        }
        txt_Param = document.getElementById(pageCtrlStr + "usrctrlSupplier_webfnparam");
        txt_Param.value = "," + cboLedgerType.value;
    }
}

function fnbranch() {
    fnelement();
    //    if (cbo_Branch.value == "-1") {
    //        cbo_StockPoint.disabled = true;
    //    }
    //    else {
    cbo_StockPoint.disabled = false;
    postBackHiddenField(pageCtrlStr + "Hid_postback");
    //    }
}

function fnLedgerType() {
    fnelement();
    hidSupplier.value = ""
    hidSupplierID.value = ""
    usrctrlSupplier.value = ""
    usrctrlsupplier_id.value = ""

    if (cboLedgerType.value == "0") {
        PnlData.style.display = "none";
        Pnlname.style.display = "none";
    }
    else {
        PnlData.style.display = "table-cell";
        Pnlname.style.display = "table-cell";

    }
}

function fnGetIfFilters() 
{
    var chkIsFilter = document.getElementById(pageCtrlStr + "chkFilters");
    var PnlDateFilter = document.getElementById(pageCtrlStr + "PnlDateFilter");
    var PanelDateFilter2 = document.getElementById(pageCtrlStr + "PanelDateFilter2");
    var PanelDateFilter3 = document.getElementById(pageCtrlStr + "PanelDateFilter3");
    var PanelDateFilter4 = document.getElementById(pageCtrlStr + "PanelDateFilter4");

    if (chkIsFilter.checked == true) 
    {
        PnlDateFilter.style.display = "table-cell";
        PanelDateFilter2.style.display = "table-cell";
        PanelDateFilter3.style.display = "table-cell";
        PanelDateFilter4.style.display = "table-cell";
    }
    else 
    {
        PnlDateFilter.style.display = "none";
        PanelDateFilter2.style.display = "none";
        PanelDateFilter3.style.display = "none";
        PanelDateFilter4.style.display = "none";
    }

} 