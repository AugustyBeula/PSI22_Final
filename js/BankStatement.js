var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var ctrlBasestr = masterctrl + "_" + contentholder + "_";

function fnGeneral() {

}

function RequestHandlerload()
{

}

function fnElements() {
    pnlBL = document.getElementById(ctrlBasestr + "pnlBL");
    FileBnkStmtUpload = document.getElementById(ctrlBasestr + "FileBnkStmtUpload");
    pnladdclear = document.getElementById(ctrlBasestr + "pnladdclear");
    pnlup = document.getElementById(ctrlBasestr + "pnlup");
    cboBankLedger = document.getElementById(ctrlBasestr + "cboBankLedger");
    hidDebitTxt = document.getElementById(ctrlBasestr + "hidDebitTxt")
    hidCreditTxt = document.getElementById(ctrlBasestr + "hidCreditTxt")
}

function getCellValue(row, headerText) {
    var headers = row.closest("table").rows[0].cells;
    var index = -1;

    for (var i = 0; i < headers.length; i++) {
        if (headers[i].innerText.trim() === headerText) {
            index = i;
            break;
        }
    }

    if (index === -1) return "";

    return row.cells[index].innerText.trim();
}

function fnvalidLedger(index) {
   

    var grid = document.getElementById(ctrlBasestr + "grdStatement");
    var row = grid.rows[index + 1];

    var deposits = getCellValue(row, hidCreditTxt);
    var withdrawals = getCellValue(row, hidDebitTxt);

    var txt_Param = document.getElementById(ctrlBasestr +"grdStatement_ctl" + pad(index + 2) + "_usrctrlLedger_" + index + "_webfnparam")
    var cboType = document.getElementById(ctrlBasestr + "grdStatement_ctl" + pad(index + 2) + "_cboType_" + index)

    if (deposits !== "") {
        //txt_Param.value = "," + cboType.value;
    }
    else if (withdrawals !== "") {
        //txt_Param.value = "," + cboType.value;
    }
    else {
        txt_Param.value = "";
    }
}

function fnselectLedger(index) {

    var grid = document.getElementById(ctrlBasestr + "grdStatement");
    var row = grid.rows[index + 1];

    var usrctrlLedgerid = document.getElementById(ctrlBasestr + "grdStatement_ctl" + pad(index + 2) + "_usrctrlLedger_" + index + "_id")
    var cboVoucherType = document.getElementById(ctrlBasestr + "grdStatement_ctl" + pad(index + 2) + "_cboVoucherType_" + index);
    var cboType = document.getElementById(ctrlBasestr + "grdStatement_ctl" + pad(index + 2) + "_cboType_" + index)

    var LedgerID = usrctrlLedgerid.value;
    LedgerID = usrctrlLedgerid.value.split(":")

    if (LedgerID[1] == "1" || LedgerID[1] == "2")
    {
        cboVoucherType.value = 6;
    }
    else
    {
        if (cboType.value == "1") {
            cboVoucherType.value = 1;
        }
        if (cboType.value == "2") {
            cboVoucherType.value = 2;
        }
    }
        
}

function pad(n) {
    return n < 10 ? "0" + n : n;
}

function clearLabel()
{
    var lblFileErrMsg = document.getElementById(ctrlBasestr + "lblFileErrMsg");
    lblFileErrMsg.innerHTML = "";
}

function validateUpload() {
    
    var strerrmsg="";
    var fileInput = document.getElementById(ctrlBasestr + "FileBnkStmtUpload");
    

    //if (cboBankLedger.value == "" || cboBankLedger.value == "-1") {
    //    strerrmsg = "Bank Ledger\n";
    //}
    

    if (!fileInput || fileInput.value === "") {
        strerrmsg += "Select a file to upload";
    }

    if (strerrmsg!="") {
        alert("Enter Valid Data for. \n" + strerrmsg)
        return false;
    }
    else {
        return true;
    }
}

function fnAdd()
{
   
    var grid = document.getElementById(ctrlBasestr + "grdStatement");
    var len;
    if (!grid) return;
    var emptyLedgerCount = 0;
    var lnkemptyLedgerCount = 0;
    var strerrmsg = "";
    var cboBankLedger = document.getElementById(ctrlBasestr + "cboBankLedger");

    var grid = document.getElementById(ctrlBasestr + "grdStatement");

    for (var i = 1; i < grid.rows.length; i++) { // skip header (row 0)
        var cellValue = grid.rows[i].cells[1].innerText; // column index (0-based)

        if (cellValue != "")
        {
            var strErrdt = fnChkFinDate(cellValue, "Bank Statement");
            if (strErrdt != "1")
                strerrmsg += strErrdt;
        }
            }

    if (cboBankLedger.value == "" || cboBankLedger.value == "-1") {
        alert("Select Bank Ledger\n");
        return false;
    }

    var BankLedger = cboBankLedger.value.split(":");    

    for (var index = 0; index < grid.rows.length - 1; index++)
    {
        var usrctrlLedgerid = document.getElementById(ctrlBasestr + "grdStatement_ctl" + pad(index + 2) + "_usrctrlLedger_" + index + "_id")
        var lnkVNo = document.getElementById(ctrlBasestr + "grdStatement_ctl" + pad(index + 2) + "_lnkVNo_" + index)

        var Ledger = usrctrlLedgerid.value.split(":")

        if (lnkVNo != null) {
            if (lnkVNo.innerText == "")
            {
                if (BankLedger[0] == Ledger[0]) {
                    strerrmsg += "Credit and Debit Ledger are Same in Row of " + (index + 1) + "\n";
                }
            }                
        }
    }

    if (strerrmsg != "")
    {
        alert(strerrmsg)
        return false;
    }   

    var rowCount = grid.rows.length - 1;
    var r = true;

    for (var index = 0; index < grid.rows.length - 1; index++) {
        var usrctrlLedgerid = document.getElementById(ctrlBasestr + "grdStatement_ctl" + pad(index + 2) + "_usrctrlLedger_" + index + "_id")
        var lnkVNo = document.getElementById(ctrlBasestr + "grdStatement_ctl" + pad(index + 2) + "_lnkVNo_" + index)

        if (lnkVNo != null)
        {
            if (lnkVNo.innerText != "")
                lnkemptyLedgerCount++;
        }
        else
        {
            if (usrctrlLedgerid.value == "")
                emptyLedgerCount++;
        }
    }

    if (lnkemptyLedgerCount === rowCount) {
        alert("Selected Record Already Raised.");
        return false;
    }

    if ((emptyLedgerCount + lnkemptyLedgerCount) === rowCount) {
        alert("Ledger Not Entered");
        return false;
    }
    else if (emptyLedgerCount > 0) {
        r = confirm("Selected Record ledger not entered fully. Do you want to continue?");
    }

    if (r == true)
        return true;
    else
        return false;

}

function initGrid() {
    
    fnElements();
    var grid = document.getElementById(ctrlBasestr + "grdStatement");
    if (!grid) return;

    for (var index = 0; index < grid.rows.length - 1; index++) {
        var cboType = document.getElementById(ctrlBasestr + "grdStatement_ctl" + pad(index + 2) + "_cboType_" + index);
        var cboVoucherType = document.getElementById(ctrlBasestr + "grdStatement_ctl" + pad(index + 2) + "_cboVoucherType_" + index);
        var lblCreatedBy = document.getElementById(ctrlBasestr + "grdStatement_ctl" + pad(index + 2) + "_lblCreatedBy_" + index);
        cboType.classList.add("readonly");
        cboVoucherType.classList.add("readonly");

        var grid = document.getElementById(ctrlBasestr + "grdStatement");
        var row = grid.rows[index + 1];

        //var deposits = getCellValue(row, "Credit");
        //var withdrawals = getCellValue(row, "Debit");
         
        var deposits = "";
        var withdrawals = "";

        if (getCellValue(row, hidCreditTxt.value) != "" && parseFloat(getCellValue(row, hidCreditTxt.value)) != "0.00")
            deposits = getCellValue(row, hidCreditTxt.value);
        //else if (getCellValue(row, "Credit") != "" && parseFloat(getCellValue(row, "Credit")) != "0.00")
        //    deposits = getCellValue(row, "Credit");
        //else if (getCellValue(row, "Credit (INR)") != "" && parseFloat(getCellValue(row, "Credit (INR)")) != "0.00")
        //    deposits = getCellValue(row, "Credit (INR)");
        //else if (getCellValue(row, "Deposit Amt.") != "" && parseFloat(getCellValue(row, "Deposit Amt.")) != "0.00")
        //    deposits = getCellValue(row, "Deposit Amt.");
        //else if (getCellValue(row, "Credit Amount") != "" && parseFloat(getCellValue(row, "Credit Amount")) != "0.00")
        //    deposits = getCellValue(row, "Credit Amount");

        if (getCellValue(row, hidDebitTxt.value) != "" && parseFloat(getCellValue(row, hidDebitTxt.value)) != "0.00")
            withdrawals = getCellValue(row, hidDebitTxt.value);
        //else if (getCellValue(row, "Debit") != "" && parseFloat(getCellValue(row, "Debit")) != "0.00")
        //    withdrawals = getCellValue(row, "Debit");
        //else if (getCellValue(row, "Debit (INR)") != "" && parseFloat(getCellValue(row, "Debit (INR)")) != "0.00")
        //    withdrawals = getCellValue(row, "Debit (INR)");
        //else if (getCellValue(row, "Withdrawal Amt.") != "" && parseFloat(getCellValue(row, "Withdrawal Amt.")) != "0.00")
        //    withdrawals = getCellValue(row, "Withdrawal Amt.");
        //else if (getCellValue(row, "Debit Amount") != "" && parseFloat(getCellValue(row, "Debit Amount")) != "0.00")
        //    withdrawals = getCellValue(row, "Debit Amount");
         
        if (deposits != "") {
            cboType.value = 1;
            if (lblCreatedBy == null)
            cboVoucherType.value = 1;
        }
        else if (withdrawals != "") {
            cboType.value = 2;
            if (lblCreatedBy == null)
            cboVoucherType.value = 2;
        }
    }
}

function fnBankStatementAdd()
{
    var grid = document.getElementById(ctrlBasestr + "grdStatement");
    if (!grid) return;

    for (var index = 0; index < grid.rows.length - 1; index++) {
        var grid = document.getElementById(ctrlBasestr + "grdStatement");
        var row = grid.rows[index + 1];

        var usrctrlLedgerid = document.getElementById(ctrlBasestr + "grdStatement_ctl" + pad(index + 2) + "_usrctrlLedger_" + index + "_id")
    }
}

//function fnGridload(index)
//{
//    

//    var cboType = document.getElementById(ctrlBasestr + "grdStatement_ctl" + pad(index + 2) + "_cboType_" + index)
//    var cboVoucherType = document.getElementById(ctrlBasestr + "grdStatement_ctl" + pad(index + 2) + "_cboVoucherType_" + index)

//    cboType.classList.add("readonly");
//    cboVoucherType.classList.add("readonly");

//    var grid = document.getElementById(ctrlBasestr + "grdStatement");
//    var row = grid.rows[index + 1];

//    var deposits = getCellValue(row, "Deposits");
//    var withdrawals = getCellValue(row, "Withdrawals");

//    if (deposits != "") {
//        cboType.value = "1";
//        cboVoucherType.value = "1";
//    }
//    else if (withdrawals != "") {
//        cboType.value = "2";
//        cboVoucherType.value = "2";
//    }
//}

//function fnTypeChange(index)
//{
//    
//    fnElements();
//    var cboType = document.getElementById(ctrlBasestr + "grdStatement_ctl" + pad(index + 2) + "_cboType_" + index)
//    var cboVoucherType = document.getElementById(ctrlBasestr + "grdStatement_ctl" + pad(index + 2) + "_cboVoucherType_" + index)

//    if (cboType.value == "1")
//    {
//        cboVoucherType.value = "1:0";
//        cboVoucherType.classList.add("readonly");
//    }
//    else
//    {
//        cboVoucherType.value = "-1"
//        cboVoucherType.classList.remove("readonly");
//    }
//}

function fnclear() {
    fnElements();
    pnlBL.style.display = "none";
    pnladdclear.style.display = "none";
    pnlup.style.display = "table-cell";
    FileBnkStmtUpload.style.display = "table-cell";
    cboBankLedger.value = "-1";
}

function fnReset()
{
    fnElements();
    FileBnkStmtUpload.value = "";
}