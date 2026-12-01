
var masterctrl = "IdeatecTransaction";
var masterctrlsec = "IdeatecMaster";
var contentholder = "ContentPlaceHolder1";
var pageCtrlStr = masterctrl + "_" + contentholder + "_";
var pageCtrlBaseStrsec = masterctrlsec + "_" + contentholder + "_";
var ctrlstrgrid = masterctrl + "_" + contentholder + "_" + "THIRDLEVEL" + "_" + "SECONDLEVEL" + "_";
var ctrlstrgridbtn = masterctrl + "_" + contentholder + "_" + "THIRDLEVEL" + "_" + "SECONDLEVEL_" + "GV_IdeaGrid_ctl01_";
var AMDVCPagectrlstr = masterctrl + "_" + contentholder + "_" + "AMDVC_";

function fnvoucher()
{
    
    postBackHiddenField(pageCtrlStr + "hidvoucher");
}

function fncredit() {
    
    postBackHiddenField(pageCtrlStr + "hidCreaditchk");
}

function fnDebit() {
    
    postBackHiddenField(pageCtrlStr + "hidDebitchk");
}
function fnFormatGrid() {
    fnload(1);
}

function RequestHandlerload() {

}
function fnGeneral() {

}

function initializeMultiselect() {


    $('#cbocredit').multiselect({
        includeSelectAllOption: true,
        enableFiltering: true,
        nonSelectedText: 'Select',
        selectAllText: 'Select All',
        maxHeight: 200,
        buttonText: function (options, select) {
            if (options.length === 0) {
                return 'Select';          // Display "Select" when no items are selected
            } else {
                return options.length + ' selected'; // Show the count of selected items
            }
        },


        enableCaseInsensitiveFiltering: true // Enable case-insensitive filtering
    });
    $('.multiselect-container > li > a').css('font-size', '12px');
    $('#cbocredit').css('font-size', '10px');
    //    $('#cboMachine').keypress('background-color', 'white');




    $('#cboDebit').multiselect({
        includeSelectAllOption: true,
        enableFiltering: true,
        nonSelectedText: 'Select',
        selectAllText: 'Select All',
        maxHeight: 200,
        buttonText: function (options, select) {
            if (options.length === 0) {
                return 'Select';          // Display "Select" when no items are selected
            } else {
                return options.length + ' selected'; // Show the count of selected items
            }
        },


        enableCaseInsensitiveFiltering: true // Enable case-insensitive filtering
    });
    $('.multiselect-container > li > a').css('font-size', '12px');
    $('#cboDebit').css('font-size', '10px');


}

// Initialize on page load
$(document).ready(function () {
    initializeMultiselect();
});

// var element = document.getElementById("cboMachine");

// Set the tabindex
// element.setAttribute("tabindex", "2");
// Reinitialize after UpdatePanel postback
Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
    initializeMultiselect();
});


function openTemplateWindow() {
    
    var pnltemplate = document.getElementById(pageCtrlStr + "pnltemplate");

    if (pnltemplate.style.display == "table-cell") {
        pnltemplate.style.display = "none";

    }
    else {
        pnltemplate.style.display = "table-cell";
    }
   

}

function fnValidate() {
    
    if (fnRestrictSplChars() == false)
        return false;
}