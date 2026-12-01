var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";

var HidFinYear;
var txtDateTo;
var ddlmonth;
var hidCurrDt;

function fnElements() {
    
    ddlmonth = document.getElementById(pageCtrlBaseStr + "ddlMonth");
    hidCurrDt = document.getElementById(pageCtrlBaseStr + "hidCurDate");
    HidFinYear = document.getElementById(pageCtrlBaseStr + "HidFinYear");
    txtDateFrom = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
    txtDateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");
    hidFinStartDate = document.getElementById(pageCtrlBaseStr + "hidFinStartDate");
    hidFinEndDate = document.getElementById(pageCtrlBaseStr + "hidFinEndDate");
    lblMsg = document.getElementById(pageCtrlBaseStr + "lblmsg");
    ddlComparision = document.getElementById(pageCtrlBaseStr + "ddlComparision");
}

function RequestHandlerload() {

}
function fnGeneral() {

}

function fnpageload() {
}

function fnvalidate() {
    fnElements();
    var strerrmsg = "";
    var strErrdt;

    if (trimAll(hidCurrDt.value) != "" && trimAll(txtDateTo.value) != "")
        if (fnCompareDt(txtDateTo.value, hidCurrDt.value) == 1)
            strerrmsg += "Date should be Less than or Equal to Current Date\n";
        else {
            var strErrdt = fnChkFinDate(txtDateTo.value, "Voucher");
            if (strErrdt != "1")
                strerrmsg += strErrdt;
        }

    if (strerrmsg != "") {
        alert("Enter valid Data For.\n" + strerrmsg);
        return false;
    }
    else
        return true;
}

function fnclear() {
    
        fnElements();

        ddlmonth.value = "-1";

        document.getElementById(pageCtrlBaseStr + "AMDVC_" + "ctrlmode").value = "0";
        var divamod = document.getElementById("divmod");
        divamod.style.display = "table-cell";

        ddlmonth.disabled = false;
        endOfMonth();
        postBackHiddenField(pageCtrlBaseStr + "hid_Clear");
}

function endOfMonth() {
    
    fnElements();
    var IntDay;
    if (ddlmonth.value != -1) {
        if (ddlmonth.value >= 4) {
            var intYear = parseInt(HidFinYear.value)
            var intMonth = (parseInt(ddlmonth.value))
            var my_date = new Date(intYear, intMonth);
            var last_date = new Date(my_date.getFullYear(), my_date.getMonth(), 0);
            IntDay = last_date.getDate()
            txtDateFrom.value = "01-" + ddlmonth.options[ddlmonth.selectedIndex].text + "-" + HidFinYear.value;
            txtDateTo.value = IntDay + "-" + ddlmonth.options[ddlmonth.selectedIndex].text + "-" + HidFinYear.value;
        }
        else {
            var intYear = (parseInt(HidFinYear.value) + 1)
            var intMonth = (parseInt(ddlmonth.value))
            var my_date = new Date(intYear, intMonth);
            var last_date = new Date(my_date.getFullYear(), my_date.getMonth(), 0);
            IntDay = last_date.getDate()
            txtDateFrom.value = "01-" + ddlmonth.options[ddlmonth.selectedIndex].text + "-" + (parseInt(HidFinYear.value) + 1);
            txtDateTo.value = IntDay + "-" + ddlmonth.options[ddlmonth.selectedIndex].text + "-" + (parseInt(HidFinYear.value) + 1);
        }
    }
    else {
        txtDateFrom.value = hidFinStartDate.value;

        const d = new Date();
        var year = d.getFullYear();

        if (HidFinYear.value == year)
            txtDateTo.value = hidCurrDt.value;
        else
            txtDateTo.value = hidFinEndDate.value;
    }
}

function valueChange(s, e) {
    postBackHiddenField(pageCtrlBaseStr + "hid_Reconciled");
}

function fnvnovalidate() {
    
    var strerrmsg = "";
    var strErrdt = "";
    var hid_CurrDt = document.getElementById(pageCtrlBaseStr + "hidCurDate");
    var txt_Date = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
    var txt_DateTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");

    if (trimAll(txt_Date.value) != "" && trimAll(txt_DateTo.value) != "") {
        if (fnCompareDt(txt_Date.value, txt_DateTo.value) == 1)
            strerrmsg += "Date From should be less than Date To \n";
    }
    if (trimAll(txt_Date.value) != "") {
        if (fnCompareDt(txt_Date.value, hid_CurrDt.value) == 1)
            strerrmsg = "Date From should be Less than or equal to Current Date \n";
    }
    if (trimAll(txt_DateTo.value) != "") {
        if (fnCompareDt(txt_DateTo.value, hid_CurrDt.value) == 1)
            strerrmsg += "Date To should be Less than or equal to Current Date \n";
    }
    if (strerrmsg != "") {

        alert("Enter Valid Data for : \n" + strerrmsg);
        return false;
    }
    else
    return true;
}

function Onreconcilecheckedchanged(s, e, index)
{
    
    fnElements();
    if (ASPxClientControl.GetControlCollection().GetByName("chkreconcile" + index).GetChecked() == true) {
        ASPxClientControl.GetControlCollection().GetByName("txtReconFlag" + index).SetText(1);
        lblMsg.innerText = "";
    }
    else
    {
        ASPxClientControl.GetControlCollection().GetByName("txtReconFlag" + index).SetText(0);
    }
}

function fnctrlclear() {
    
    fnElements();
    txtDateFrom.value = hidFinStartDate.value;
    txtDateTo.value = hidCurrDt.value;
    ddlComparision.value = 0;
}