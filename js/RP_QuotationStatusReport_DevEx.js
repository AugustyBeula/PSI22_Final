var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";
//var chkdetailed;



function fnElements() {
    HidFinYear = document.getElementById(pageCtrlBaseStr + "HidFinYear");
    cbomonth = document.getElementById(pageCtrlBaseStr + "cbomonth");
    txtDateFrom = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
    txtDateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");
    cboBranch = document.getElementById(pageCtrlBaseStr + "cboBranch");
    hidFinStartDate = document.getElementById(pageCtrlBaseStr + "hidFinStartDate");
    hidDefaultEndDate = document.getElementById(pageCtrlBaseStr + "hidDefaultEndDate");
    cboExport = document.getElementById(pageCtrlBaseStr + "cboExport");
    //cboAgainst = document.getElementById(pageCtrlStr + "cboAgainst");
    hidCustomer = document.getElementById(pageCtrlBaseStr + "hidCustomer");
    usrctrlCust = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_txtsearch");
    //cboOrderBy = document.getElementById(pageCtrlBaseStr + "cboOrderBy");
    //cboOrder = document.getElementById(pageCtrlBaseStr + "cboOrder");
}


function OnBtnToggleCustomWindowClick(s, e) {
    fnElements();
    
    if (gv_QuatationStat.IsCustomizationWindowVisible())
        gv_QuatationStat.HideCustomizationWindow();
        else
        gv_QuatationStat.ShowCustomizationWindow();
        UpdateBtnToggleCustomWindowText();
    }

function UpdateBtnToggleCustomWindowText() {
    fnElements();
 
        var text = "";
        text = gv_QuatationStat.IsCustomizationWindowVisible() ? "Hide" : "Show";
        text += " Customization Window";
        btnToggleCustomWindow.SetText(text);
    }

function OnCustomizationWindowCloseUp(s, e) {
    UpdateBtnToggleCustomWindowText();
}
function fnCustomizationWindowClear() {
    fnElements();
    
 
    gv_QuatationStat.HideCustomizationWindow();
        UpdateBtnToggleCustomWindowText();
    }







function fnchkchange() {
    
    fnElements();

    var PnlMaster = document.getElementById(pageCtrlBaseStr + "PnlMaster");

    PnlMaster.style.display = "table-cell";
    postBackHiddenField(pageCtrlBaseStr + "hidCustCheckChanged");
}

function fnCustomerValidate() {
    fnElements();
    txtCustParm = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_webfnparam");
    if (trimAll(txtCustParm.value) == "")
        if (trimAll(usrctrlCust.value) == "") {
            hidCustomer.value = "";
        }

}
function fnCustSelected() {
    
    fnElements();
    usrctrlCustomer = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_txtsearch");
    usrctrlCustomerId = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_id");
    hidCustomer = document.getElementById(pageCtrlBaseStr + "hidCustomer");
    hidcustomerid = document.getElementById(pageCtrlBaseStr + "hidcustomerid");
    hidCustomer.value = usrctrlCustomer.value;
    hidcustomerid.value = usrctrlCustomerId.value;
    hidCustomer.value = usrctrlCustomer.value;
}




function fnhdcall() {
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

function fnGetchkFilters() {

    var chkIsFilter = document.getElementById(pageCtrlBaseStr + "chkFilters");
    var PnlDateFilter = document.getElementById(pageCtrlBaseStr + "PnlDateFilter");
    var PnlMaster = document.getElementById(pageCtrlBaseStr + "PnlMaster");
       PnlMaster.style.display = "table-cell";
}

function fnvnovalidate() {

    fnCustomizationWindowClear();

    
    var strerrmsg = "";
    var strErrdt = "";
    var hid_CurrDt = document.getElementById(pageCtrlBaseStr + "hidCurDate");
    var txt_Date = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
    var txt_DateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");
    var txtVnoFrom = document.getElementById(pageCtrlBaseStr + "txtVoucherFrom");
    var txtVnoTo = document.getElementById(pageCtrlBaseStr + "txtVoucherTo");

    if (txtVnoFrom.value != "" && txtVnoTo.value != "") {
        if (parseInt(txtVnoFrom.value) > parseInt(txtVnoTo.value)) {
            strerrmsg += "V.No From should be Less than or Equal to V.No To \n";
        }
    }

    if (trimAll(txt_Date.value) != "" && trimAll(txt_DateTo.value) != "") {
        if (fnCompareDt(txt_Date.value, txt_DateTo.value) == 1)
            strerrmsg += "V.Date From should be less than V.Date To \n";
    }
    if (trimAll(txt_Date.value) != "") {
        if (fnCompareDt(txt_Date.value, hid_CurrDt.value) == 1)
            strerrmsg = "V.Date From should be Less than or equal to Current Date \n";
    }
    if (trimAll(txt_DateTo.value) != "") {
        if (fnCompareDt(txt_DateTo.value, hid_CurrDt.value) == 1)
            strerrmsg += "V.Date To should be Less than or equal to Current Date \n";
    }
    if (strerrmsg != "") {

        alert("Enter Valid Data for : \n" + strerrmsg);
        return false;
    }
    else
        var chkIsFilter = document.getElementById(pageCtrlBaseStr + "chkFilters");
    var PnlDateFilter = document.getElementById(pageCtrlBaseStr + "PnlDateFilter");
  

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
    var txtVnoFrom = document.getElementById(pageCtrlBaseStr + "txtVoucherFrom");
    var txtVnoTo = document.getElementById(pageCtrlBaseStr + "txtVoucherTo");
    var PnlMaster = document.getElementById(pageCtrlBaseStr + "PnlMaster");
    hidcustomerid = document.getElementById(pageCtrlBaseStr + "hidcustomerid");
    txt_Date.value = hidFinStartDate.value;
    txt_DateTo.value = hidDefaultEndDate.value;
    hidCustomer.value = "";
    usrctrlCust.value = "";
    hidcustomerid.value = "";
    cboExport.value = "1";
    txtVnoFrom.value = "";
    txtVnoTo.value = "";
    //cboOrder.value = "-1";
    //cboOrderBy.value = "1";

        PnlMaster.style.display = "table-cell";      
    }


