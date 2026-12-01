var strerrmsg;
var transactionctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";
var ctrlstr = transactionctrl + "_" + contentholder + "_";

var ddlcolplan;
var ddlcolApproved;

function fnElements() {
    txtDateFrom = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
    txtDateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");
    hidCurrDt = document.getElementById(pageCtrlBaseStr + "hidCurrDt");
    hidFinStartDate = document.getElementById(pageCtrlBaseStr + "hidFinStartDate");
    hidFromDte = document.getElementById(pageCtrlBaseStr + "hidFromDte");
    hidToDte = document.getElementById(pageCtrlBaseStr + "hidToDte");
    cboExport = document.getElementById(pageCtrlBaseStr + "cboExport");
    cboEMode = document.getElementById(pageCtrlBaseStr + "cboEMode");
    hidDefaultEndDate = document.getElementById(pageCtrlBaseStr + "hidDefaultEndDate");
    hidcustomerid = document.getElementById(pageCtrlBaseStr + "hidcustomerid");
    hidcustomer = document.getElementById(pageCtrlBaseStr + "hidcustomer");
    usrctrlCustomerId = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_id");
    usrctrlCustomer = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_txtsearch");

    vnofrom = document.getElementById(pageCtrlBaseStr + "txtVoucherFrom").value;
    vnoto = document.getElementById(pageCtrlBaseStr + "txtVoucherTo").value;

    hdnScreenWidth = document.getElementById(pageCtrlBaseStr + "hdnScreenwid");
    hdnScreenheight = document.getElementById(pageCtrlBaseStr + "hdnScreeheight");
    pnlIndentInvoice = document.getElementById(pageCtrlBaseStr + "pnlIndentInvoice");
    cboSaleVoucherType = document.getElementById(pageCtrlBaseStr + "cboSaleVoucherType");
    cboInvoiceType = document.getElementById(pageCtrlBaseStr + "cboInvoiceType");
    CboTax = document.getElementById(pageCtrlBaseStr + "CboTax");
    cboStockPoint = document.getElementById(pageCtrlBaseStr + "cboStockPoint");
    txtItem = document.getElementById(pageCtrlBaseStr + "txtItem");
    hidPartNumber = document.getElementById(pageCtrlBaseStr + "hidPartNumber");
    hidPartNumberID = document.getElementById(pageCtrlBaseStr + "hidPartNumberID");
    hiditem = document.getElementById(pageCtrlBaseStr + "hiditem");
    hiditemID = document.getElementById(pageCtrlBaseStr + "hidItemID");
    usrctrlPartNumberid = document.getElementById(pageCtrlBaseStr + "usrctrlPartNumber_id");
    usrctrlPartNumber = document.getElementById(pageCtrlBaseStr + "usrctrlPartNumber_txtsearch");
    cboBillAgainst = document.getElementById(pageCtrlBaseStr + "cboBillAgainst");
    cbochargetype = document.getElementById(pageCtrlBaseStr + "cbochargetype");
    hidExec = document.getElementById(pageCtrlBaseStr + "hidExecname");
    hidExecutiveID = document.getElementById(pageCtrlBaseStr + "hidExec");
    usrctrlExecid = document.getElementById(pageCtrlBaseStr + "usrctrlExec_id");
    ExecutiveName = document.getElementById(pageCtrlBaseStr + "usrctrlExec_txtsearch")
    usrctrlExec = document.getElementById(pageCtrlBaseStr + "usrctrlExec_txtsearch");
    ddlcolplan=document.getElementById(pageCtrlBaseStr + "ddlcolplan");
    ddlcolApproved = document.getElementById(pageCtrlBaseStr + "ddlcolApproved");
     
 
}



function fninvoiceDateno() {
    fnCustomizationWindowClear();
    strerrmsg = ""
    var hid_CurrDt = document.getElementById(pageCtrlBaseStr + "hidCurrDt");
    var txt_Date = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
    var txt_DateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");
    var usrctrlVoucherNoFrm = document.getElementById(pageCtrlBaseStr + "txtVoucherFrom");
    var usrctrlVoucherNoTo = document.getElementById(pageCtrlBaseStr + "txtVoucherTo");


    if (trimAll(txt_Date.value) != "") {
        if (fnCompareDt(txt_Date.value, hid_CurrDt.value) == 1)
            strerrmsg = "Date From should be Less than or equal to Current Date\n";
    }


    if (trimAll(txt_DateTo.value) != "") {
        if (fnCompareDt(txt_DateTo.value, hid_CurrDt.value) == 1)
            strerrmsg = "Date To should be Less than or equal to Current Date\n";
    }

    if (trimAll(txt_Date.value) != "" && trimAll(txt_DateTo.value) != "") {
        if (fnCompareDt(txt_Date.value, hid_CurrDt.value) == 1)
            strerrmsg = "Date From should be Less than or equal to Current Date\n";
        else if (fnCompareDt(txt_DateTo.value, hid_CurrDt.value) == 1)
            strerrmsg = "Date To should be Less than or equal to Current Date\n";
        else if (fnCompareDt(txt_Date.value, txt_DateTo.value) == 1)
            strerrmsg = "Date From should be less than Date To\n";

    }
    if (trimAll(usrctrlVoucherNoFrm.value) != "" && trimAll(usrctrlVoucherNoTo.value) != "") {
        if (parseInt(usrctrlVoucherNoFrm.value) > parseInt(usrctrlVoucherNoTo.value))
            strerrmsg = ("Voucher No From Should be less than Voucher No To");
    }


    if (strerrmsg != "") {
        alert("Enter Valid Data for\n" + strerrmsg);
        return false;
    }
    else
        var chkIsFilter = document.getElementById(pageCtrlBaseStr + "chkFilters");
    var PnlDateFilter = document.getElementById(pageCtrlBaseStr + "PnlDateFilter");
    if (chkIsFilter.checked == false) {
        PnlDateFilter.style.display = "table-cell"
    }
    else {
        PnlDateFilter.style.display = "none"
    }
    chkIsFilter.checked = false;
    return true;
}

function fnexporttype() {
    fnElements();
    var err = "";
    if ((cboEMode.value == 0) && (cboExport.value == 0)) {
        err = "Select Export Option And Export Type \n";
    }
    else if (cboEMode.value == 0) {
        err = "Select Export Option \n";
    }
    else if (cboExport.value == 0) {
        err = "Select Export Type \n";
    }
    if (err != "") {
        alert(err)
        return false
    }
    return true
}


function fnctrlclear() {
    fnElements();
    fnCustomizationWindowClear();

    txtDateFrom.value = hidFinStartDate.value;
    txtDateTo.value = hidDefaultEndDate.value;
    //            hidCurrDt=document.getElementById(pageCtrlBaseStr+"hidCurrDt");
    //            hidFinStartDate=document.getElementById(pageCtrlBaseStr+"hidFinStartDate");      
    //            hidFromDte=document.getElementById(pageCtrlBaseStr+"hidFromDte");
    //            hidToDte=document.getElementById(pageCtrlBaseStr+"hidToDte");  
    cboExport.value = "2";
    cboEMode.value = "1";
    hidcustomer.value = ""
    usrctrlCustomerId.value = ""
    usrctrlCustomer.value = ""
    usrctrlExec.value = "";
    usrctrlExecid.value = "";

    vnofrom = ""
    vnoto = ""

    cboSaleVoucherType.value = "0";
    cboInvoiceType.value = "0";
    CboTax.value = "-1";
    cboStockPoint.value = "-1";
    txtItem.value = "";;
    //usrctrlItem.value = "";
    usrctrlPartNumberid.value = "";
    usrctrlPartNumber.value = "";
    cboBillAgainst.value = "0";
    cbochargetype.value = "0";
    ddlcolplan.value = "-1";
    ddlcolApproved.value = "-1";

    usrctrlPartNumber.value = "";
    txtItem.value = "";
    hidPartNumber.value = "";
    hiditem.value = "";
    hidPartNumberID.value = "";
    hiditemID.value = "";
    //postBackHiddenField(pageCtrlBaseStr+"hidctrlclear");
}

function fnGetIfFilters() 
{
    var chkIsFilter = document.getElementById(pageCtrlBaseStr + "chkFilters");
    var PnlDateFilter = document.getElementById(pageCtrlBaseStr + "PnlDateFilter");
    var PnlItemContrl = document.getElementById(pageCtrlBaseStr + "PnlItemContrl");


    if (chkIsFilter.checked == true) {
        PnlDateFilter.style.display = "table-cell";
    }
    else {
        PnlDateFilter.style.display = "none";

    }

}
function scrResolution() {

    fnElements()
    var swidth = screen.width;
    hdnScreenWidth.value = swidth - 50;
    pnlIndentInvoice.style.width = swidth - 50;
}

//function UpdateButtonText() {
//    var text = PurchaseOrderStatus.IsCustomizationWindowVisible() ? "Hide" : "Show";
//    text += " Customization Window";
//    POStatus.SetText(text);
//}
//function PurchaseOrderStatus_CustomizationWindowCloseUp(s, e) {
//    UpdateButtonText();
//}

function onShowChooserClick(s, e) {
    UpdateCustomizationWindowVisibility();
}
function grid_CustomizationWindowCloseUp(s, e) {
    UpdateButtonText();
}
function UpdateCustomizationWindowVisibility() {
    if (gv_IndentInvoice.IsCustomizationWindowVisible())
        gv_IndentInvoice.HideCustomizationWindow();
    else
        gv_IndentInvoice.ShowCustomizationWindow();
    UpdateButtonText();
}
function UpdateButtonText() {
    var text = "";
    var text = gv_IndentInvoice.IsCustomizationWindowVisible() ? "Hide" : "Show";
    text += " Customization Window";
    btShowColumnChooser.SetText(text);
}
function gv_IndentInvoice_CustomizationWindowCloseUp(s, e) {
    UpdateButtonText();
}

function fnCustomizationWindowClear(s, e) {
    gv_IndentInvoice.HideCustomizationWindow();
    UpdateButtonText();
    //    fnctrlclear();
}

function fnCustomerValidate() {
    
    fnElements();
    txtCustParm = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_webfnparam");
    if (trimAll(txtCustParm.value) == "")
        if (trimAll(usrctrlCustomer.value) == "") {
            hidcustomer.value = "";
        }

}

function fnCustSelected() {
    
    fnElements();
    hidcustomer.value = usrctrlCustomer.value;
    hidcustomerID.value = usrctrlCustomerId.value;
}

function fnExecutiveValidate() {
    
    fnElements();

    ExecutiveName = document.getElementById(pageCtrlBaseStr + "usrctrlExec_txtsearch")
    if (trimAll(ExecutiveName.value) == "") {
        hidExec.value = "";
    }
}



function fnExecutiveSelected() {
    
    fnElements();
    hidExec.value = ExecutiveName.value;
    hidExecutiveID.value = usrctrlExecid.value;
}

function fnItemselectedPartNumber() {

    fnElements();
    var ItemPartNumber = new Array();
    var strSplitTxt = usrctrlPartNumber.value;
    ItemPartNumber = strSplitTxt.split(",");
    if (ItemPartNumber.length > 1)
    {
        usrctrlPartNumber.value = ItemPartNumber[0];
        txtItem.value = ItemPartNumber[1];
        hidPartNumber.value = ItemPartNumber[0];
        hiditem.value = ItemPartNumber[1];
        hidPartNumberID.value = usrctrlPartNumberid.value;
        hiditemID.value = usrctrlPartNumberid.value;
    }
    
}

function fnPartNumberValidate() {
    debugger 
    fnElements();
    txt_ParamPart = document.getElementById(pageCtrlBaseStr + "usrctrlPartNumber_webfnparam");
    if (trimAll(txt_ParamPart.value) == "")
    if (trimAll(usrctrlPartNumber.value) == "") {
            hidPartNumber.value = "";
            hiditem.value = "";
            hiditemID.value = "";
            txtItem.value = "";
        }

}
