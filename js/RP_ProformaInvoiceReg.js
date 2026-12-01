
var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";


var hidFromDte;
var hidToDte;
var txtDateFrom;
var txtDateTo;
var hidDefaultEndDate;
var usrctrlPartNumber;
var txtItem;
var chkDetail;
var hidPartNumber;
var hidItem;
var hidItemID;
var hidCustomer;
var usrctrlCust;

function fnElements() {
    txtDateFrom = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
    txtDateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");
    hidCurrDt = document.getElementById(pageCtrlBaseStr + "hidCurrDt");
    hidFinStartDate = document.getElementById(pageCtrlBaseStr + "hidFinStartDate");
    hidFromDte = document.getElementById(pageCtrlBaseStr + "hidFromDte");
    hidToDte = document.getElementById(pageCtrlBaseStr + "hidToDte");
    hidDefaultEndDate = document.getElementById(pageCtrlBaseStr + "hidDefaultEndDate");
    usrctrlPartNumber = document.getElementById(pageCtrlBaseStr + "usrctrlPartNumber_txtsearch");
    txtItem = document.getElementById(pageCtrlBaseStr + "txtItem");
    chkDetail = document.getElementById(pageCtrlBaseStr + "chkReportType");
    hidPartNumber = document.getElementById(pageCtrlBaseStr + "hidPartNumber");
    hidItem = document.getElementById(pageCtrlBaseStr + "hidItem");
    hidItemID = document.getElementById(pageCtrlBaseStr + "hidItemID");
    hidCustomer = document.getElementById(pageCtrlBaseStr + "hidCustomer");
    usrctrlCust = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_txtsearch");
    }

    function fnPartNumberValidate() {
        fnElements();
        txt_ParamPart = document.getElementById(pageCtrlBaseStr + "usrctrlPartNumber_webfnparam");
        if (trimAll(txt_ParamPart.value) == "")
            if (trimAll(usrctrlPartNumber.value) == "") {
            hidPartNumber.value = "";
            hidItem.value = "";
            hidItemID.value = "";
            txtItem.value = "";
        }

    }

    function fnCustomerValidate() {
       
        fnElements();
        txtCustParm = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_webfnparam");
        if (trimAll(txtCustParm.value) == "")
            if (trimAll(usrctrlCust.value) == "") {
            hidCustomer.value = "";
        }

    }

    function fnchkDetail() {
     
        fnElements();
        if (chkDetail.checked == true) {
            usrctrlPartNumber.disabled = false
        }
        else {
            usrctrlPartNumber.value = "";
            hidItem.value = "";
            hidPartNumber.value = "";
            hidItemID.value = "";
            txtItem.value = "";
            usrctrlPartNumber.disabled = true;
        }
    }

    function fnItemselectedPartNumber() {
        fnElements();
        var ItemPartNumber = new Array();
        var strSplitTxt = usrctrlPartNumber.value;
        ItemPartNumber = strSplitTxt.split(",");
        usrctrlPartNumber.value = ItemPartNumber[0];
        txtItem.value = ItemPartNumber[1];
        hidPartNumber.value = ItemPartNumber[0];
        hidItem.value = ItemPartNumber[1];
        hidItemID.value = usrctrlPartNumber.value;
    }

    function fnCustSelected() {
        fnElements();
        hidCustomer.value = usrctrlCust.value;
    }

function fnDatevalidate() {
    fnElements();
    var strerrmsg = "";


    if (trimAll(txtDateFrom.value) != "" && trimAll(txtDateTo.value) != "") {
        hidFromDte.value = txtDateFrom.value;
        hidToDte.value = txtDateTo.value;

        if (fnChkFinDate(txtDateFrom.value, "From ") != 1) {
            var strErrdt = fnChkFinDate(txtDateFrom.value, "From ");
            strerrmsg += strErrdt;
        }
        else if (fnChkFinDate(txtDateTo.value, "To ") != 1) {
            var strErrdt = fnChkFinDate(txtDateTo.value, "To ");
            strerrmsg += strErrdt;
        }
        else if (fnCompareDt(txtDateFrom.value, hidCurrDt.value) == 1) {
            strerrmsg += "From Date should be <=  Current Date\n";
        }
        else if (fnCompareDt(txtDateTo.value, hidCurrDt.value) == 1) {
            strerrmsg += " ToDate should be <= Current Date\n";
        }
        else if (fnCompareDt(txtDateFrom.value, txtDateTo.value) == 1) {
            strerrmsg = "ToDate  should be Greaterthan or equal to FromDate\n";
        }
    }
    if (strerrmsg != "") {
        alert("Enter Valid Data for\n" + strerrmsg);
        return false;
    }
    else
        return true;
}
