
//var strService = "InvoiceServiceVer1";
//var masterctrl = "IdeatecTransaction";
//var masterCtrls = "IdeatecMaster";
//var contentholder = "usrctrlHeader";
//var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";
//var ctrlBasestrDollar = masterctrl + "$" + contentholder + "$";
//var pageCtrlStr = masterCtrls + "_" + contentholder + "_";

var nightModeEnabled = false;
var hidToggleCheck;

function enableNightMode() {
    

    document.body.style.backgroundColor = "#f5f1df";
    document.body.style.color = "#000";
    document.body.style.filter = "brightness(80%) sepia(20%) hue-rotate(-5deg) saturate(150%)";
}

function disableNightMode() {
    
    document.body.style.backgroundColor = "#fff";
    document.body.style.color = "#fff";
    document.body.style.opacity = "1";
    document.body.style.filter = "none";
}

function fnchange() {
    
    var cboDark = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_cboDark");
    if (cboDark.value == "2"){
        enableNightMode();
    }
    else
    {
        disableNightMode();
    }
}

function fnLightChange() {
    
    var hidListDark = document.getElementById("IdeatecTransaction_usrctrlHeader_hidListDark");
    
    if (hidListDark.value == "1") {
        disableNightMode();
    }
    else
    {
        enableNightMode();
    }

}
function fnLightChangeee() {
    
    var hidListDark = document.getElementById("IdeatecMaster_usrctrlHeader_hidListDark");

    if (hidListDark.value == "1") {
        disableNightMode();
    }
    else {
        enableNightMode();
    }

}
function fnListPage() {
    
        var hidListDark = document.getElementById("usrctrlHeader_hidListDark");
    if (hidListDark == null) {
        hidListDark = document.getElementById("ctrlheader_hidListDark");
        if (hidListDark == null){
            hidListDark = document.getElementById("GRID_header_hidListDark");
        }
    }

    if (hidListDark.value == "1") {
        disableNightMode();
    }
    else {
        enableNightMode();
    }

}

function fnLedgerListPage() {
    
    var hidListDark = document.getElementById("hidListDark");
    if (hidListDark.value == "1") {
        disableNightMode();
    }
    else {
        enableNightMode();
    }
}