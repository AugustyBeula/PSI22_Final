
var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlStr = masterctrl + "_" + contentholder + "_";
var ctrlBasestr = masterctrl + "_" + contentholder + "_";

function fnElements() {
    chk_Defaults = document.getElementById(pageCtrlStr + "chkDefaults");
    cbo_FirstAC = document.getElementById(pageCtrlStr + "cboFirstAC");
    chk_DB = document.getElementById(pageCtrlStr + "chkDB");
    hid_year = document.getElementById(pageCtrlStr + "hidyear");
    chk_lstDB = document.getElementById(pageCtrlStr + "chklstDB");
    chk_CR = document.getElementById(pageCtrlStr + "chkCR");
    chk_lstCR = document.getElementById(pageCtrlStr + "chklstCR");
    hid_CRID = document.getElementById(pageCtrlStr + "hidCRID");
    hid_DBID = document.getElementById(pageCtrlStr + "hidDBID");
    Hid_ChangeIndex = document.getElementById(pageCtrlStr + "HidChangeIndex");
    hid_test = document.getElementById(pageCtrlStr + "hidtest");
    hid_ChkCRCount = document.getElementById(pageCtrlStr + "hid_ChkCRCount");
    hid_ChkDBCount = document.getElementById(pageCtrlStr + "hid_ChkDBCount");
}

function fnChk(flag) {
    fnElements();
    if (flag == 1) {
        Hid_ChangeIndex.value = "1";
        postBackHiddenField(pageCtrlStr + "hidChk");
    }
    if (flag == 2) {
        Hid_ChangeIndex.value = "2";
        postBackHiddenField(pageCtrlStr + "hidChk");
    }
}

function fnChkALL(flag) {
    fnElements();
    if (flag == 1) {
        Hid_ChangeIndex.value = "1";
        postBackHiddenField(pageCtrlStr + "hidSessclr");
    }
    if (flag == 2) {
        Hid_ChangeIndex.value = "2";
        postBackHiddenField(pageCtrlStr + "hidSessclr");
    }
}

function fnGeneral() {

}

function RequestHandlerload() {

}

function fnUpdate() {
    
    var strerrmsg = "";
    var strchk_lstDB = "";
    var strchk_lstCR = "";
    var result = "";

    fnElements();
    for (i = 0; i < hid_ChkDBCount.value; i++) {
        chk_lstDB = document.getElementById(pageCtrlStr + "chklstDB_" + i);
        if (chk_lstDB.checked == true) {
            strchk_lstDB = "1";
        }
    }

    for (i = 0; i < hid_ChkCRCount.value; i++) {
        chk_lstCR = document.getElementById(pageCtrlStr + "chklstCR_" + i);
        if (chk_lstCR.checked == true) {
            strchk_lstCR = "1";
        }
    }

    if (strchk_lstCR != "1" && strchk_lstDB != "1") {
        strerrmsg = "Applicable Assign/Modify Ledgers \n";
    }

    if (strerrmsg != "") {
        alert("Enter Valid Data for.\n" + strerrmsg);
        return false;
    }
    else
    {
        if (strchk_lstDB == "1")
        {
            result = confirm("Do you want to Assign this ledger type ?")
            if (result == true)
                return true;
            else
                return false;
        }
        else if (strchk_lstCR == "1")
        {
            result = confirm("Do you want to Release this ledger type ?")
            if (result == true)
                return true;
            else
                return false;
        }
        else
        {
            return true;
        }
    }
}

function fnReset()
{
    fnElements();
    chk_DB.checked = false;
    chk_CR.checked = false;
}