// JScript File
var strService = "ProductionExpensesService";
var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlStr = masterctrl + "_" + contentholder + "_" + "THIRDLEVEL" + "_" + "SECONDLEVEL" + "_";
var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";
var ctrlBasestrDollar = masterctrl + "$" + contentholder + "$";
var ctrlBasestr = masterctrl + "_" + contentholder + "_";
var GridCtrlStr = masterctrl + "_" + contentholder + "_" + "THIRDLEVEL" + "_";
var PageGridCtrl = masterctrl + "_" + contentholder + "_" + "THIRDLEVEL" + "_" + "SECONDLEVEL" + "_" + "GV_IdeaGrid_ctl01" + "_";

var txtVoucherNo;
var txtDate;
var btnDate;
//var cboVoucherType;
var chkCash;
var chkCredit;
var usrctrlLedgerName;
var usrctrlLedgerNameID;
var txtRemarks;
var hidID;
var hidyear;
var hidGridFormat;
var hidDate;
var hid_LedgerID;
var gv_ID;
var pnlCheck;

function fnGeneral() {

}

function fnFormatGrid() {
   

    //var hid_MaxUomScale = document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
    var hid_GridFormat = document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
    if (trimAll(hid_GridFormat.value) != "") {
        var strData = hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
        fnFormatIdeaGrid(pageCtrlStr + "GV_IdeaGrid", strData, RatePrecision);
    }
    fnload(1);
}

function fnservice() {
    return strService;
}

function fnLedgerselected() {
    hid_LedgerID = document.getElementById(ctrlstr + "hid_LedgerID");
    hid_LedgerID.value = document.getElementById(ctrlstr + "usrctrlLedger_id").value;
}

function fnElements() {
    txtVoucherNo = document.getElementById(pageCtrlBaseStr + "txtVoucherNo");
    txtDate = document.getElementById(pageCtrlBaseStr + "txtDate");
    btnDate = document.getElementById(pageCtrlBaseStr + "btnDate");
    //cboVoucherType = document.getElementById(pageCtrlBaseStr + "cboVoucherType");
    chkCash = document.getElementById(pageCtrlBaseStr + "chkCash");
    chkCredit = document.getElementById(pageCtrlBaseStr + "chkCredit");
    usrctrlLedgerName = document.getElementById(pageCtrlBaseStr + "usrctrlLedgerName_txtsearch");
    usrctrlLedgerNameID = document.getElementById(pageCtrlBaseStr + "usrctrlLedgerName_id");
    txtRemarks = document.getElementById(pageCtrlBaseStr + "txtRemarks");
    hidID = document.getElementById(pageCtrlBaseStr + "hidID");
    hidyear = document.getElementById(pageCtrlBaseStr + "hidyear");
    hidDate = document.getElementById(pageCtrlBaseStr + "hidDate");
    hidGridFormat = document.getElementById(pageCtrlBaseStr + "hidGridFormat");
    hid_LedgerID = document.getElementById(pageCtrlBaseStr + "hid_LedgerID");
    gv_ID = document.getElementById(pageCtrlStr + "GV_IdeaGrid");
    pnlCheck = document.getElementById(pageCtrlBaseStr + "pnlCheck");
    hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
}


function fnvalidate() {
    fnElements();
    var strErrMsg = "";

    if (trimAll(txtDate.value) == "") {
        strErrMsg = "Date \n";
    }

    if (trimAll(hidDate.value) != "" && trimAll(txtDate.value) != "")
        if (fnCompareDt(txtDate.value, hidDate.value) == 1)
        strErrMsg += "Production Expenses Date should be <= to Current Date\n";
    else {
        var strErrdt = fnChkFinDate(txtDate.value, "Production Expenses");
        if (strErrdt != "1")
            strErrMsg += strErrdt;
    }

//    if (trimAll(cboVoucherType.value) == "-1") {
//        strErrMsg += "Voucher Type \n";
    //    }


    if (trimAll(usrctrlLedgerNameID.value) == "") {
        strErrMsg += "Ledger Name \n";
    }

    if (gv_ID.rows.length <= 1 || gv_ID == null) {
        strErrMsg += "Production Expenses Details  \n";
    }

    var tr = txtRemarks.value.length
    if (tr > 1000)
        strerrmsg += "Remarks length with in 1000 Characters\n";
        
        
    if (strErrMsg != "") {
        alert("Enter Valid Data for \n" + strErrMsg);
        return false;
    }
    else
        return true;

}

function CallWebMethod(methodType) {
    lblMsg = document.getElementById("lblmsg");
    lblMsg.innerText = "";

    var stractive = true;
    var strinactive = false;
    var strparam = "";

    fnElements();

    switch (methodType) {
        case "insert":
            if (updateChecking() == true) {
                ModeFlag = true;

                strparam = fnconcat("ProductionExpensesID", OleDbTypeBigInt, 0, 1);
                strparam += fnconcat("BranchID", OleDbTypeInteger, "BID", 1);
                strparam += fnconcat("Year", OleDbTypeInteger, hidyear.value, 1);
                strparam += fnconcat("Date", OleDbTypeDBDate, txtDate.value, 1);
                if (chkCash.checked == true)
                    strparam += fnconcat("TypeID", OleDbTypeBigInt, 1, 1);
                else if (chkCredit.checked == true)
                    strparam += fnconcat("TypeID", OleDbTypeBigInt, 2, 1);
                strparam += fnconcat("FA_LedgerID", OleDbTypeInteger, usrctrlLedgerNameID.value, 1);
                strparam += fnconcat("TotalAmount", OleDbTypeCurrency, "totamt", 1);
                strparam += fnconcat("TotalTaxAmount", OleDbTypeCurrency,"tottaxamt" , 1);
                strparam += fnconcat("GrandTotalAmount", OleDbTypeCurrency,"grandamt" , 1);
                strparam += fnconcat("Remarks", OleDbTypeVarChar, fnNewLineChar(txtRemarks.value), 1);
                return strparam + "^" + hidSessionId.value;
                break;
            }
            else {
                alert("Update the Grid Details");
                return "";
            }

        case "update":
            if (updateChecking() == true) {
                ModeFlag = true;

                strparam = fnconcat("ProductionExpensesID", OleDbTypeBigInt, hidID.value, 1);
                strparam += fnconcat("BranchID", OleDbTypeInteger, "BID", 1);
                strparam += fnconcat("Year", OleDbTypeInteger, hidyear.value, 1);
                strparam += fnconcat("Date", OleDbTypeDBDate, txtDate.value, 1);
                if (chkCash.checked == true)
                    strparam += fnconcat("TypeID", OleDbTypeBigInt, 1, 1);
                else if (chkCredit.checked == true)
                    strparam += fnconcat("TypeID", OleDbTypeBigInt, 2, 1);
                strparam += fnconcat("FA_LedgerID", OleDbTypeInteger, usrctrlLedgerNameID.value, 1);
                strparam += fnconcat("TotalAmount", OleDbTypeCurrency, "totamt", 1);
                strparam += fnconcat("TotalTaxAmount", OleDbTypeCurrency, "tottaxamt", 1);
                strparam += fnconcat("GrandTotalAmount", OleDbTypeCurrency, "grandamt", 1);
                strparam += fnconcat("Remarks", OleDbTypeVarChar, fnNewLineChar(txtRemarks.value), 1);
                return strparam + "^" + txtVoucherNo.value + "^" + hidSessionId.value;
                break;
            }
            else {
                alert("Update the Grid Details");
                return "";
            }

        case "delete":
            ModeFlag = true;
            strparam = fnconcat("ProductionExpensesID", OleDbTypeInteger, hidID.value, 0);
            return strparam + "^" + txtVoucherNo.value + "^" + hidSessionId.value;
            break;

        case "Search":
            return "../Search/Search2005.aspx?tgnm=sr_ProductionExpenses";
            break;

        case "Report":
              window.open("../Reports/RP_Manufacture_ProductionExpenses.aspx");
              break;
 
        case "print":
            window.open("../Reports/RP_ProductionExpenses.aspx?ID=" + hidID.value);
            break;
        case "clear":
            return hidSessionId.value;
            break;
    }
}

function updateChecking() {
    fnGetGridElements();
    if (trimAll(txt_JobID.value) == "")
        return true;
    else
        return false;
}


function fnInsert(result) {
    var lblMsg = document.getElementById("lblmsg");
    var divaadd = document.getElementById("divadd");
    var lblAlertMsg = document.getElementById("lblAlertMsg");
    if (lblAlertMsg != null)
        lblAlertMsg.innerHTML = "";
    if (result == -1 || result == -100) {
        divadd.style.display = "table-cell";
        if (result != "-1")
            fnDisErr("Production Expenses:" + result, 1, "Insertion", "Inserted", lblMsg);
        else
            fnDisErr("Production Expenses", result, "Insertion", "Inserted", lblMsg);
        fnAddReset();
    }
    else {
        if (result.indexOf(":") != "-1") {
            var ponoid = result.split(":");
            if (fnIsValidNumber(ponoid[1]) == true) {
                txtVoucherNo.value = ponoid[1];
                hidID.value = ponoid[0];
                lblMsg.innerHTML = "<b>New  Production Expenses :" + ponoid[1] + " </b>  Successfully Saved."
                var hid_popup=document.getElementById(ctrlBasestr+"HidPopUp");
                if(hid_popup.value>"0")
                {
                  self.close();
                  window.opener.fnrefresh();
                }
                fnclear();
                fnAddctrlSetting();
            }
            else {
                divadd.style.display = "table-cell";
                lblMsg.innerText = result;
            }
        }
        else {
            fnAddReset();
            divadd.style.display = "table-cell";
            lblMsg.innerText = result;
        }
    }
}

function fnUpdate(result) {
    lblMsg = document.getElementById("lblmsg");
    var divamod = document.getElementById("divmod");
    var lblAlertMsg = document.getElementById("lblAlertMsg");
    if (lblAlertMsg != null)
        lblAlertMsg.innerHTML = "";
    if (result == -1 || result == -100) {
        divamod.style.display = "table-cell";
        fnDisErr("Production Expenses", result, "Updation", "Updated", lblMsg);
        fnusrctrl_moddelBlock();
    }
    else {
        if (result == "1") {
            fnDisErr("Production Expenses", result, "Updation", "Updated", lblMsg);
            fnctrlSetting();
        }
        else {
            fnusrctrl_moddelBlock();
            divamod.style.display = "table-cell";
            lblMsg.innerText = result;
        }
    }
}

function fnDelete(result) {
    lblMsg = document.getElementById("lblmsg");
    fnDelDisErr("Production Expenses", result, "Deletion", "Deleted", lblMsg);
}

function fnclear() {    
    fnElements();
    if (ModeFlag == false) {
//        cboVoucherType.value = "-1";
        //        cboVoucherType.disabled = false;
        txtDate.value = hidDate.value;
        txtVoucherNo.value = "";
        usrctrlLedgerName.value = "";
        usrctrlLedgerNameID.value = "";
        usrctrlLedgerName.disabled = false;
        txtRemarks.value = "";
        postBackHiddenField(pageCtrlBaseStr + "hid_SessClear");
    }

    GridBtnAdd = document.getElementById(pageCtrlStr + "GridView_btnAdd");
    if (GridBtnAdd != null)
        GridBtnAdd.style.display = "none";

    GridBtnUpdate = document.getElementById(pageCtrlStr + "GridView_btnUpdate");
    if (GridBtnUpdate != null)
        GridBtnUpdate.style.display = "none";

    GridBtnClear = document.getElementById(pageCtrlStr + "btnClear");
    if (GridBtnClear != null)
        GridBtnClear.style.display = "none";

    if (gv_ID != null) {
        for (i = 0; i < gv_ID.rows.length; i++) {
            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length - 1].style.display = "none";
            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length - 2].style.display = "none";
        }
        gv_ID.disabled = true;
    }
    if (ModeFlag == true) {
//        cboVoucherType.disabled = true;
        usrctrlLedgerName.disabled = true;
    }
    fnusctrl_Clear();
}



function fnCashCredit() {
   //Clearing ledger name when cash and credit changes umai 25-Dec-2014
   fnElements();
   usrctrlLedgerName.value = "";
   usrctrlLedgerNameID.value="";
   
}

function fnLedgerValidate() {
    fnElements();
    txtLedgerParam = document.getElementById(pageCtrlBaseStr + "usrctrlLedgerName_webfnparam");
    
    if (chkCash.checked == true) {
        txtLedgerParam.value = "," + 1;
    }
    if (chkCredit.checked == true) {
        txtLedgerParam.value = "," + 2;
    }
}