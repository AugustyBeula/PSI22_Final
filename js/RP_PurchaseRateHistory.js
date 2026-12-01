var strerrmsg;
var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlBaseStr1 = masterctrl + "_" + contentholder + "_";

var usrctrlPartNumber;
var txtItem;
var hidPartNumber;
var hidItem;
var hidItemID;
var usrctrlItem;
var usrctrlItemid;
var usrctrlPartNumberid;

function fnElements() {
    usrctrlPartNumber = document.getElementById(pageCtrlBaseStr1 + "usrctrlPartNumber_txtsearch");
    usrctrlPartNumberid = document.getElementById(pageCtrlBaseStr1 + "usrctrlPartNumber_id");
    txtItem = document.getElementById(pageCtrlBaseStr1 + "txtItem");
    hidPartNumber = document.getElementById(pageCtrlBaseStr1 + "hidPartNumber");
    hidItem = document.getElementById(pageCtrlBaseStr1 + "hiditem");
    hidItemID = document.getElementById(pageCtrlBaseStr1 + "hidItemId");
    usrctrlItem = document.getElementById(pageCtrlBaseStr1 + "usrctrlItem_txtsearch");
    usrctrlItemid = document.getElementById(pageCtrlBaseStr1 + "usrctrlItem_id");
    usrctrlItemidList = document.getElementById(pageCtrlBaseStr1 + "usrctrlItem_lstitems");
                       
   
}

function fnexporttype()
 {

    var err = "";
    var cboExport = document.getElementById(pageCtrlBaseStr1 + "cboExport").value;
    if (cboExport == -1)
    {
        err = "Select Export Type \n";
    }
    if (err != "") 
    {
        alert(err)
        return false
    }
    return true
}

function fnFromToDateCompareValidate()
 {
    strerrmsg = ""
    var txt_Date = document.getElementById(pageCtrlBaseStr1 + "txtDateFrom");
    var txt_DateTo = document.getElementById(pageCtrlBaseStr1 + "txtDateTo");
    var hid_CurrDt = document.getElementById(ctrlstr + "hidCurrDt");

    if (trimAll(txt_Date.value) == "")
        strerrmsg += "Date From\n";
    if (trimAll(txt_DateTo.value) == "")
        strerrmsg += "Date To\n";


    if (trimAll(txt_Date.value) != "" && trimAll(txt_DateTo.value) != "") 
   {
       if (fnCompareDt(txt_Date.value, txt_DateTo.value) == 1)
           strerrmsg += "From date should be less than or equal to To Date\n";
       else if (fnCompareDt(txt_Date.value, hid_CurrDt.value) == 1)
           strerrmsg = "Date From should be Less than or equal to Current Date\n";
       //else if (fnCompareDt(txt_DateTo.value, hid_CurrDt.value) == 1)
           //strerrmsg = "Date To should be Less than or equal to Current Date\n";
       

    }
    if (strerrmsg != "") {
        alert(strerrmsg);
        return false;
    }

    return true;
}


function fnPartNumberValidate() {
    
    fnElements();
    txt_ParamPart = document.getElementById(pageCtrlBaseStr1 + "usrctrlPartNumber_webfnparam");
    if (trimAll(txt_ParamPart.value) == "")
        if (trimAll(usrctrlPartNumber.value) == "") {
            hidPartNumber.value = "";
            hidItem.value = "";
            hidItemID.value = "";
            usrctrlPartNumberid.value = "";
            usrctrlItem.value = "";
            usrctrlItemid.value = "";
            txt_ItemList = document.getElementById(pageCtrlBaseStr1 + "usrctrlItem_lstitems");
            txt_ItemList.disabled = false;
            usrctrlItem.disabled = false;

        }

}

function fnItemValidate() {
    
    fnElements();
    txt_ParamPart = document.getElementById(pageCtrlBaseStr1 + "usrctrlItem_webfnparam");
    if (trimAll(txt_ParamPart.value) == "")
        if (trimAll(usrctrlItem.value) == "") {
            hidPartNumber.value = "";
            hidItem.value = "";
            hidItemID.value = "";
            usrctrlItemid.value = "";
            usrctrlPartNumber.value = "";
            usrctrlPartNumberid.value = "";
            txt_ItemList = document.getElementById(pageCtrlBaseStr1 + "usrctrlPartNumber_lstitems");
            txt_ItemList.disabled = false;
            usrctrlItem.disabled = false;

        }

}

function fnItemselectedPart() {
    
    fnElements();
    usrctrlItem.disabled = false;
    var ItemPartNumber = new Array();
    var strSplitTxt = usrctrlPartNumber.value;
    ItemPartNumber = strSplitTxt.split(",");
    if (ItemPartNumber.length > 1) {
        usrctrlPartNumber.value = ItemPartNumber[0];
        usrctrlItem.value = ItemPartNumber[1];
        hidPartNumber.value = ItemPartNumber[0];
        hidItem.value = ItemPartNumber[1];
        hidItemID.value = usrctrlPartNumberid.value;
        usrctrlItem.disabled = false;
    }

}

function fnItemselected() {
    
    fnElements();
    usrctrlPartNumber.disabled = false;
    var ItemPartNumber = new Array();
    var strSplitTxt = usrctrlItem.value;
    ItemPartNumber = strSplitTxt.split(",");
    if (ItemPartNumber.length > 1) {
        usrctrlItem.value = ItemPartNumber[0];
        usrctrlPartNumber.value = ItemPartNumber[1];
        hidItem.value = ItemPartNumber[0];
        hidPartNumber.value = ItemPartNumber[1];
        hidItemID.value = usrctrlItemid.value;
        usrctrlPartNumber.disabled = false;
    }

}
        
        
        