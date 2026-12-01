
var masterctrl = "IdeatecTransaction";
var masterctrlsec = "IdeatecMaster";
var contentholder = "ContentPlaceHolder1";
var pageCtrlStr = masterctrl + "_" + contentholder + "_";
var pageCtrlBaseStrsec = masterctrlsec + "_" + contentholder + "_";
var ctrlstrgrid = masterctrl + "_" + contentholder + "_" + "THIRDLEVEL" + "_" + "SECONDLEVEL" + "_";
var ctrlstrgridbtn = masterctrl + "_" + contentholder + "_" + "THIRDLEVEL" + "_" + "SECONDLEVEL_" + "GV_IdeaGrid_ctl01_";
var AMDVCPagectrlstr = masterctrl + "_" + contentholder + "_" + "AMDVC_";

var strService = "TN_PurchaseReceipt_Service";

var strparam = ""
function fnElements() {
    
    txt_Supplier = document.getElementById( "usrctrlSupplier_txtsearch");
    txt_Supplierid = document.getElementById( "usrctrlSupplier_id");
    hidSupplierGST = document.getElementById( "hidSupplierGST");
    hidSupplierStateID = document.getElementById( "hidSupplierStateID");
    hidSupplierID = document.getElementById( "hidSupplierID");
    hidSupplierName = document.getElementById( "hidSupplierName");
    btnNew = document.getElementById( "btnnew");
    pnlsupplier = document.getElementById("pnlsupplier")
    DDlGST = document.getElementById( "DDlGST")
    DDlType = document.getElementById( "DDlType")
    ddlVochClass = document.getElementById("ddlVochClass")
    cboVoucherType = document.getElementById( "cboVoucherType")
    hidCreditLadgerId = document.getElementById( "hidCreditLadgerId")
    hidCreditLadgerName = document.getElementById( "hidCreditLadgerName")
    hidDebitLadgerName = document.getElementById( "hidDebitLadgerName")
    hidDebitLadgerId = document.getElementById( "hidDebitLadgerId")

    hidPVCreditLadgerId = document.getElementById( "hidPVCreditLadgerId")
    hidPVCreditLadgerId = document.getElementById( "hidPVCreditLadgerId")
    hidPVDebitLadgerName = document.getElementById( "hidPVDebitLadgerName")
    hidPVDebitLadgerId = document.getElementById( "hidPVDebitLadgerId")


    hidTDSCreditLadgerId = document.getElementById( "hidTDSCreditLadgerId")
    hidTDSCreditLadgerName = document.getElementById( "hidTDSCreditLadgerName")
    hidTDSDebitLadgerName = document.getElementById( "hidTDSDebitLadgerName")
    hidTDSDebitLadgerId = document.getElementById( "hidTDSDebitLadgerId")

    pnltdslbl = document.getElementById( "pnltds")
   
    DDlTds = document.getElementById( "DDlTds")

    hidPVCreditAmt = document.getElementById( "hidPVCreditAmt")
    hidPVdebitAmt = document.getElementById( "hidPVdebitAmt")
    hidTDSCreditAmt = document.getElementById( "hidTDSCreditAmt")
    hidTDSdebitAmt = document.getElementById( "hidTDSdebitAmt")
    txtnar = document.getElementById( "txtnar")
    txtRef = document.getElementById( "txtRef")
    txtGSTNO = document.getElementById( "txtGSTNO")
    cboTemplate = document.getElementById( "cboTemplate")
    hidvouchertype = document.getElementById( "hidvouchertype")
    PnlPVLinklbl = document.getElementById( "PnlPVLinklbl")
    pnlCredit = document.getElementById("pnlCredit")
    pnltds = document.getElementById("pnltds")


    hiddate = document.getElementById("hiddate")

    HidcreditBR = document.getElementById("HidcreditBR")
    hiddebitBR = document.getElementById("hiddebitBR")
    HidPVCreditBR = document.getElementById("HidPVCreditBR")
    HidTDSPayableLedgerid = document.getElementById("HidPVCreditBR")
    hidid = document.getElementById("hidid")

}
function RequestHandlerload() {


}


function fnGeneral() {


}
function openTemplateWindow() {
    
    var pnltemplate = document.getElementById( "pnltemplate");
    pnltemplate.style.display = "table-cell";

}
function closeTemplatePopupReq() {
    
    //document.getElementById('overlay').style.display = 'none';
    var pnltemplate = document.getElementById( "pnltemplate");
    pnltemplate.style.display = 'none';
    postBackHiddenField("hidTemplate");
}

function closeTemplatePopup() {
    
    //document.getElementById('overlay').style.display = 'none';
    var pnltemplate = document.getElementById( "pnltemplate");
    pnltemplate.style.display = 'none';
}

function postBackHiddenField(hiddenFieldID) {

    var hiddenField = $get(hiddenFieldID);
    if (hiddenField) {
        hiddenField.value = (new Date()).getTime();
        __doPostBack(hiddenFieldID, '');
    }
}


function SelfClose() {
    
        // fallback if opened as standalone page
   //window.opener.LoadTemplate();
   //     window.open('', '_self');
   //     window.close();
    var HidFileId = document.getElementById( "HidFileId");


        const params = new URLSearchParams(window.location.search);
        const parentName = params.get("parent") || "VoucherPage";  // default

    // Get reference to Voucher window
        var voucherWindow = window.open("", parentName);

        if (voucherWindow && !voucherWindow.closed) {
            if (typeof voucherWindow.LoadTemplate === "function") {
                voucherWindow.LoadTemplate(HidFileId.value);  // Call parent function
            }
        }
        window.open('', '_self');
        window.close();  // close PDFViewer tab
    
}


function fnTemplateChange() {
    
    postBackHiddenField("Hidvoucher");
}

function fnAmountchange(result) {

    
   
    var gvwLeaddays = document.getElementById( "gvwCredit")
 //   var gridcontent = "ctl00_ctl00_ASPxSplitter1_Content_ContentSplitter_MainContent_ASPxSplitter1_"
    var txttotval
    if (gvwLeaddays.rows.length < 10) {
        txttotval = document.getElementById("gvwCredit_ctl0" + gvwLeaddays.rows.length + "_lblTotvalue");
    }
    else {
        txttotval = document.getElementById("gvwCredit_ctl" + gvwLeaddays.rows.length + "_lblTotvalue");

    }

    var total = 0;
    var hidTotdaysValue = document.getElementById( "hidCreditAmt");

   
    for (inti = 1; inti <= gvwLeaddays.rows.length - 1; inti++) {

        if (inti > 0) {
            if ((inti) < 10)
                strPrefix = "gvwCredit_ctl0";
            else
                strPrefix = "gvwCredit_ctl";

            var txtAmount = document.getElementById(strPrefix + (inti) + "_txtAmount");
            var _txtLedgerId = document.getElementById(strPrefix + (inti) + "_usrctrlcreditledgers_txtsearch");

            //if (_txtLedgerId != null && _txtLedgerId.value == "") {
            //    alert("Select Ledger");
            //    txtAmount.value = "";
            //    return;
            //}



            if (txtAmount != null && txtAmount.value != "" && txtAmount.value != "0") {

                if (_txtLedgerId != null && _txtLedgerId.value == "") {
                    //    alert("Select Ledger");
                    showToast("Select Ledger");
                    txtAmount.value = "";
                    return;
                }
                else {
                    // Correct selection → hide toast
                    hideToast();
                }

               
            }

            //if (txtAmount != null && txtAmount.value != "") {
            //    total += parseFloat(txtAmount.value);
            //}
            

            if (txtAmount != null && txtAmount.value.trim() != "") {
                var val = parseFloat(txtAmount.value);

                if (!isNaN(val)) {
                    total += val;
                }
                else {
                    return;
                }
            }



        }
    }
    txttotval.innerText = 0;
    txttotval.innerText = total.toFixed(2);
    hidTotdaysValue.value = total.toFixed(2);
}

function fnAmountDebitchange(result) {

    

    var gvwLeaddays = document.getElementById( "gvwDebit")
 //   var gridcontent = "ctl00_ctl00_ASPxSplitter1_Content_ContentSplitter_MainContent_ASPxSplitter1_"
    var txttotval
    if (gvwLeaddays.rows.length < 10) {
        txttotval = document.getElementById("gvwDebit_ctl0" + gvwLeaddays.rows.length + "_lblTotvalue");
    }
    else {
        txttotval = document.getElementById("gvwDebit_ctl" + gvwLeaddays.rows.length + "_lblTotvalue");

    }

    var total = 0;
    var hidTotdaysValue = document.getElementById( "hiddebitAmt");

  
    for (inti = 1; inti <= gvwLeaddays.rows.length - 1; inti++) {

        if (inti > 0) {
            if ((inti) < 10)
                strPrefix = "gvwDebit_ctl0";
            else
                strPrefix = "gvwDebit_ctl";

            var txtAmount = document.getElementById(strPrefix + (inti) + "_txtdebitAmount");
            var _txtLedgerId = document.getElementById(strPrefix + (inti) + "_usrctrldebitledgers_txtsearch");
            if (txtAmount != null && txtAmount.value != "" && txtAmount.value != "0") {

                if (_txtLedgerId != null && _txtLedgerId.value == "") {
                    //  alert("Select Ledger");
                    showToast("Select Ledger");
                    txtAmount.value = "";
                    return;
                }
                else {
                    // Correct selection → hide toast
                    hideToast();
                }

                if (txtAmount != null && txtAmount.value.trim() != "") {
                    var val = parseFloat(txtAmount.value);

                    if (!isNaN(val)) {
                        total += val;
                    }
                    else {
                        return;
                    }
                }
            }
        }
    }
    txttotval.innerText = 0;
    txttotval.innerText = total.toFixed(2);
    hidTotdaysValue.value = total.toFixed(2);
}

function fn_AllowonlyNumeric(s, e) {
    
    var theEvent = e.htmlEvent || window.event;
    var key = theEvent.keyCode || theEvent.which;
    key = String.fromCharCode(key);
    // Allow digits, dot, and minus
    var regex = /[0-9\.\-]/;
    if (!regex.test(key)) {
        theEvent.returnValue = false;
        if (theEvent.preventDefault)
            theEvent.preventDefault();
    }
}

function parseCustomDate(dateStr) {
    var parts = dateStr.split("-");
    var day = parseInt(parts[0], 10);
    var monthStr = parts[1].toLowerCase();
    var year = parseInt(parts[2], 10);

    var months = {
        jan: 0, feb: 1, mar: 2, apr: 3, may: 4, jun: 5,
        jul: 6, aug: 7, sep: 8, oct: 9, nov: 10, dec: 11
    };

    return new Date(year, months[monthStr], day);
}

function formatDate(date) {
    var months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
    return ("0" + date.getDate()).slice(-2) + "-" +
           months[date.getMonth()] + "-" +
           date.getFullYear();
}
function validateDate(curdt, seldt) {
    var currentDateStr = curdt; // current date
    var selectedDateStr = seldt; // selected date

    if (selectedDateStr === "") return true;

    var currentDate = parseCustomDate(currentDateStr);
    var selectedDate = parseCustomDate(selectedDateStr);

    var year = currentDate.getFullYear();
    var month = currentDate.getMonth(); // 0 = Jan

    var fromDate, toDate;

    if (month >= 3) {
        // Current date is between Apr–Dec
        fromDate = new Date(year, 3, 1);      // 01-Apr-current year
        toDate = new Date(year + 1, 2, 31);   // 31-Mar-next year
    } else {
        // Current date is between Jan–Mar
        fromDate = new Date(year - 1, 3, 1);  // 01-Apr-previous year
        toDate = new Date(year, 2, 31);       // 31-Mar-current year
    }

    if (selectedDate < fromDate || selectedDate > toDate) {
       
        return "Date should be within Financial Year (" +
            formatDate(fromDate) + " - " + formatDate(toDate) + ")"
       
        
    }

    return "";
}



function fnChkFinDate(StrDt, StrMsg) {
    var hidstdt = document.getElementById("hidStartDt");
    var hidenddt = document.getElementById("hidEndDt");
    //if(trimAll(hidstdt.value)!="" && trimAll(hidenddt.value)!="") 
    if ((fnCompareDt(StrDt, hidstdt.value) != 1 && fnCompareDt(StrDt, hidstdt.value) != 0) || (fnCompareDt(StrDt, hidenddt.value) != 2 && fnCompareDt(StrDt, hidenddt.value) != 0))
        return StrMsg + " Date should be with in Financial Year  (" + hidstdt.value + " - " + hidenddt.value + ") \n";
    else
        return "1";

}


function fnAddValidate() {
    
    fnElements();
    var hiddebitAmt = document.getElementById( "hiddebitAmt");
    var hidCreditAmt = document.getElementById( "hidCreditAmt");
    var hid_Date = document.getElementById( "hidcurdate");
    var txtdate = document.getElementById( "txtDate");
    gvwDebit = document.getElementById( "gvwDebit")
    gvwCredit = document.getElementById( "gvwCredit")


    gvPVCredit = document.getElementById( "gvPVCredit")
    gvPVdebit = document.getElementById( "gvPVdebit")

    gvwTDSdebit = document.getElementById( "gvwTDSdebit")
    gvwTDSCredit = document.getElementById( "gvwTDSCredit")

    var strERR=""
         
    if (fnRestrictSplChars() == false)
        return false;

    if (ddlVochClass.value == -1) {
        strERR = "Voucher Classification\n"
    }


    if (DDlGST.value == -1) {
        strERR += "GST\n"
    }

    if (DDlTds.value == -1) {
        strERR += "TDS\n"
    }

    if (DDlType.value == -1) {
        strERR += "Type\n"
    }

    if (txt_Supplierid.style.display == "table-cell" || txt_Supplierid.style.display == "") {
        if ((DDlType.value != 2) && (DDlGST.value != 2)) {
            if (txt_Supplierid != null) {
                if (txt_Supplierid.value == "") {
                    strERR += "Supplier\n"
                }


            }
        }

        else if ((DDlType.value != 2)) {
            if (txt_Supplierid != null) {
                if (txt_Supplierid.value == "") {
                    strERR += "Supplier\n"
                }


            }
        }

        else if (DDlGST.value != 2) {
            if (txt_Supplierid != null) {
                if (txt_Supplierid.value == "") {
                    strERR += "Supplier\n"
                }


            }
        }
    }

   
    if (ddlVochClass.value != 1) {
        if (txtGSTNO.className != "hiddencol") {
            if (trimAll(txtGSTNO.value) != "") {
                if (txtGSTNO.value != "GST Exempted" && txtGSTNO.value != "Unregistered")
                    if ((trimAll(txtGSTNO.value).length > 15) || (trimAll(txtGSTNO.value).length < 15)) {
                        strERR += "GST No must be 15 Digits \n";
                    }
            }
        }
    }

   
    if (trimAll(hid_Date.value) != "" && trimAll(txtdate.value) != "")
        hiddate.value = txtdate.value
    if (fnCompareDt(txtdate.value, hid_Date.value) == 1) {

        strERR += " Date should be Less than or Equal to Current Date\n";
    }
    


    //  strERR += validateDate(hid_Date.value, hiddate.value);
    if (ddlVochClass.value != 1) {
        var fynyear = 0

        fynyear = fnChkFinDate(hiddate.value, "Voucher upload");
        if (fynyear != 1) {
            strERR += fynyear
        }
    }

    if (ddlVochClass.value != 1 && ddlVochClass.value != -1 ) {
        if (pnlCredit.className != "hiddencol") {
            if (gvwCredit != null) {
                var total = 0
                for (inti = 1; inti < gvwCredit.rows.length; inti++) {

                    if ((inti ) < 10)
                        strPrefix = "gvwCredit_ctl0";
                    else
                        strPrefix = "gvwCredit_ctl";
                    var txtAmount = document.getElementById(strPrefix + (inti) + "_txtAmount");
                    // Skip header or non-data rows
                    if (!txtAmount) continue;




                    var Amount = txtAmount.value.trim();

                    // Check if any field is filled
                    var anyHasValue = Amount !== "";

                    // Check if any field is empty
                    var anyEmpty = Amount === "" || Amount == 0;

                    // If user started filling the row but left something empty
                    if (anyEmpty) {
                        strERR += "Please fill all row Amount field in Credit and must be greater than 0\n"
                        break;

                    }
                    if (txtAmount != null && txtAmount.value != "") {
                        total += parseFloat(txtAmount.value);
                    }
                }
                hidCreditAmt.value = total.toFixed(2);
            }

            if (gvwDebit != null) {
                var total = 0
                for (inti = 1; inti < gvwDebit.rows.length; inti++) {

                    if ((inti ) < 10)
                        strPrefix = "gvwDebit_ctl0";
                    else
                        strPrefix = "gvwDebit_ctl";
                    var txtAmount = document.getElementById(strPrefix + (inti) + "_txtdebitAmount");
                    // Skip header or non-data rows
                    if (!txtAmount) continue;


                    var Amount = txtAmount.value.trim();

                    // Check if any field is filled
                    var anyHasValue = Amount !== "";

                    // Check if any field is empty
                    var anyEmpty = Amount === "" || Amount == 0;

                    // If user started filling the row but left something empty
                    if (anyEmpty) {

                        strERR += "Please fill all row Amount field in Debit and must be greater than 0\n"
                        break;
                    }

                    if (txtAmount != null && txtAmount.value != "") {
                        total += parseFloat(txtAmount.value);
                    }
                }
                hiddebitAmt.value = total.toFixed(2);

            }
        }
        

        if (hidSupplierID.value != "" && DDlType.value == 2) {
            if (PnlPVLinklbl.className != "hiddencol") {
                if (gvPVCredit != null) {
                    if (gvPVCredit.rows.length > 1) {
                        var total = 0
                        for (inti = 1; inti < gvPVCredit.rows.length; inti++) {

                            if ((inti) < 10)
                                strPrefix = "gvPVCredit_ctl0";
                            else
                                strPrefix = "gvPVCredit_ctl";
                            //     gvPVCredit_ctl02_txtLedgerId
                            var txtLedgerId = document.getElementById(strPrefix + (inti) + "_txtLedgerId");
                            var txtAmount = document.getElementById(strPrefix + (inti) + "_txtAmount");
                            // Skip header or non-data rows

                            if (!txtAmount) continue;

                            //if (txtLedgerId.value == "" && txtAmount.value != "") {
                            //    strERR += "Please Select all row Ledgers field in Payment Voucher Credit \n"
                            //    break;
                            //}



                            if (txtLedgerId.value != "") {
                                var Amount = txtAmount.value.trim();

                                // Check if any field is filled
                                var anyHasValue = Amount !== "";

                                // Check if any field is empty
                                var anyEmpty = Amount === "" || Amount == 0;

                                // If user started filling the row but left something empty
                                if (anyEmpty) {
                                    strERR += "Please fill all row Amount field in Payment Voucher Credit and must be greater than 0\n"
                                    break;

                                }

                            }
                            if (txtAmount != null && txtAmount.value != "") {
                                total += parseFloat(txtAmount.value);
                            }
                        }

                        hidPVCreditAmt.value = total.toFixed(2);
                    }
                }

                if (gvPVdebit != null) {
                    if (gvPVdebit.rows.length > 1) {
                        var total = 0
                        for (inti = 1; inti < gvPVdebit.rows.length; inti++) {

                            if ((inti) < 10)
                                strPrefix = "gvPVdebit_ctl0";
                            else
                                strPrefix = "gvPVdebit_ctl";
                            var txtLedgerId = document.getElementById(strPrefix + (inti) + "_txtLedgerId");
                            var txtAmount = document.getElementById(strPrefix + (inti) + "_txtdebitAmount");
                            // Skip header or non-data rows
                            if (!txtAmount) continue;


                            if (txtLedgerId.value != "") {
                                var Amount = txtAmount.value.trim();

                                // Check if any field is filled
                                var anyHasValue = Amount !== "";

                                // Check if any field is empty
                                var anyEmpty = Amount === "" || Amount == 0;

                                // If user started filling the row but left something empty
                                if (anyEmpty) {

                                    strERR += "Please fill all row Amount field in Payment Voucher Debit and must be greater than 0\n"
                                    break;
                                }
                            }

                            if (txtAmount != null && txtAmount.value != "") {
                                total += parseFloat(txtAmount.value);
                            }
                        }

                        hidPVdebitAmt.value = total.toFixed(2);
                    }
                }


            }
        }




        if (DDlTds.value == 1 && hidSupplierID.value != "") {
            if (pnltds.className != "hiddencol") {
                if (gvwTDSCredit != null) {

                    for (inti = 1; inti < gvwTDSCredit.rows.length; inti++) {

                        if ((inti) < 10)
                            strPrefix = "gvwTDSCredit_ctl0";
                        else
                            strPrefix = "gvwTDSCredit_ctl";
                        var txtAmount = document.getElementById(strPrefix + (inti) + "_txtAmount");
                        // Skip header or non-data rows
                        if (!txtAmount) continue;

                        var Amount = txtAmount.value.trim();

                        // Check if any field is filled
                        var anyHasValue = Amount !== "" || Amount == 0;

                        // Check if any field is empty
                        var anyEmpty = Amount === "" || Amount == 0;

                        // If user started filling the row but left something empty
                        if (anyEmpty) {
                            strERR += "Please fill all row Amount field in TDS Payabale Credit and must be greater than 0\n"
                            break;

                        }
                    }

                }

                if (gvwTDSdebit != null) {
                    for (inti = 1; inti < gvwTDSdebit.rows.length; inti++) {

                        if ((inti) < 10)
                            strPrefix = "gvwTDSdebit_ctl0";
                        else
                            strPrefix = "gvwTDSdebit_ctl";
                        var txtAmount = document.getElementById(strPrefix + (inti) + "_txtdebitAmount");
                        // Skip header or non-data rows
                        if (!txtAmount) continue;

                        var Amount = txtAmount.value.trim();

                        // Check if any field is filled
                        var anyHasValue = Amount !== "";

                        // Check if any field is empty
                        var anyEmpty = Amount === "" || Amount == 0;

                        // If user started filling the row but left something empty
                        if (anyEmpty) {

                            strERR += "Please fill all row Amount field in TDS Voucher Debit and must be greater than 0\n"
                            break;
                        }
                    }
                }



            }


        }




        var credit = parseFloat(hidCreditAmt.value) || 0;
        var debit = parseFloat(hiddebitAmt.value) || 0;

        if (credit !== debit) {
            strERR += "Credit and Debit Amount should be equal\n";
        }

       
        //if (hidCreditAmt.value != hiddebitAmt.value) {
        //    strERR += "Credit and Debit Amount should be equal\n"
        //}
        if (DDlType.value == 2 && DDlGST.value == 1) {

            var credit = parseFloat(hidPVCreditAmt.value) || 0;
            var debit = parseFloat(hidPVdebitAmt.value) || 0;

            if (credit !== debit) {
                strERR += "Payment Voucher  Credit and Debit Amount should be equal\n";
            }


            //if (hidPVCreditAmt.value != hidPVCreditAmt.value) {



            //    strERR += "Payment Voucher  Credit and Debit Amount should be equal\n"
            //}
        }

        if (DDlTds.value == 1) {
            var credit = parseFloat(hidTDSCreditAmt.value) || 0;
            var debit = parseFloat(hidTDSdebitAmt.value) || 0;

            if (credit !== debit) {
                strERR += "TDS Payable Credit and Debit Amount should be equal\n";
            }


            //if (hidTDSCreditAmt.value != hidTDSdebitAmt.value) {
            //    strERR += "TDS Payable Credit and Debit Amount should be equal\n"
            //}
        }

    }

   if (strERR != "") {
       alert("Enter Valid Data for.\n" + strERR);
       return false
   }
    // all rows valid
   return true;

}
function bindPdfOnce(pdfUrl) {
    
    var iframe = document.getElementById( "pdfPreview");

    if (!iframe) return;

    // 🔥 Already loaded → do nothing (NO flicker)
    if (iframe.getAttribute("data-loaded") === "1") {
        return;
    }

    iframe.src = pdfUrl;
    iframe.setAttribute("data-loaded", "1");
}


function fnSupplierSearch(flag) {
    
    fnElements();

    if (flag == 1)
        window.open("../General/GN_SupplierPopup.aspx?pathflag=11");
    if (flag == 2) {      
            if (trimAll(hidSupplierID.value) != "")
                window.open("../Masters/Supplier.aspx?id=" + hidSupplierID.value + "&popup=1");
            else
                window.open("../Masters/Supplier.aspx?popup=1&Suppliername=" + document.getElementById("usrctrlSupplier_txtsearch").value); 

    }
    if (flag == 3)
        window.open("../Masters/Item.aspx?popup=1");
}

function fnsupplierAssign(result) {
    
    if (result != 1) {
        var strsupplierid = result.split(":");
        txt_SupplierID = document.getElementById( "usrctrlSupplier_id");
        txt_Supplier = document.getElementById( "usrctrlSupplier_txtsearch");
        txt_SupplierID.value = strsupplierid[0];
        txt_Supplier.value = strsupplierid[1];
        fnSupplierselected();
    }
}

function fnSupplierselected() {
    


    fnElements();
    //              fnclearCtrl();
   
            txt_Supplierid.value = txt_Supplierid.value;
            hidSupplierID.value = txt_Supplierid.value;
            hidSupplierName.value = txt_Supplier.value;
        
    if (hidSupplierID.value != "")
        btnNew.value = "View"
    else
        btnNew.value = "New"
 

//    strparam = fnconcat("SupplierID", OleDbTypeInteger, txt_Supplierid.value, 0);
  //  fnCallWSParam("TN_PurchaseReceipt_Service", strparam, "GetSupplierGST", "fnSupplierGST")
    postBackHiddenField("hidSupplierSelect");
    bindPdfOnce(document.getElementById("hidFiledata").value);
  //  fnclearCtrl();
}


function fnSupplierGST(result) {
    
    var strerrmsg = "";
    strmessage = "";
    fnElements();
    var res = result;
    var det = res.split("^");
    hidSupplierStateID.value = det[0];
    hidSupplierGST.value = det[1];
    //           if(det[0] <= 0)
    //            {
    //             if (fnCompareDt(txt_Date .value,hidGSTApplicable.value) != 2)
    //                {
    //                strerrmsg+="Supplier State\n";
    //                }
    //            }
    //            if (det[1] != 1){
    //                if (fnCompareDt(txt_Date.value,hidGSTApplicable.value) != 2)
    //                {
    //                strerrmsg+="Supplier GST No\n";
    //                 }
    //               }  
    //               
    //            if(strerrmsg!="")
    //            {
    //                alert("Enter Valid Data for.\n" +strerrmsg);
    //                document.getElementById(pageCtrlStr+"usrctrlSupplier_id").value = "";
    //                document.getElementById(pageCtrlStr+"usrctrlSupplier_txtsearch").value= "";
    //                return false;
    //            }
    if (det[0] > 0 || det[1] == 0) {
        if (det.length != 0) {
            txtAddress.value = det[3] + "\n" + det[4] + "\n" + det[5] + " - " + det[6] + "\n" + det[7] + "\n" + det[8];
        }
    }
    if (det[2] > 0) {
        cboGSTScheme.value = det[2]

        //          if(det[2] != 1 && det[2] != 5)
        //          {
        //          chkExcTax.checked=false;
        //          chkExcTax.disabled=true;
        //          }
        //          else
        //          {
        //          chkExcTax.checked=false;
        //          chkExcTax.disabled=false;
        //          }          
    }


        //          else if(det[2] == 2)
        //          {
        //          cboGSTScheme.value="2"
        //          }
    else {
        cboGSTScheme.value = "0"
    }
    if (det[2] != 4) {
        if (det[0] <= 0) {
            if (fnCompareDt(txt_Date.value, hidGSTApplicable.value) != 2) {
                strerrmsg += "Supplier State\n";
                txtAddress.value = "";
            }
        }

        if (det[1] != 1) {
            if (fnCompareDt(txt_Date.value, hidGSTApplicable.value) != 2) {
                strerrmsg += "Supplier GST No\n";
                txtAddress.value = "";
            }
        }
    }
    if (strerrmsg != "") {
        alert("Enter Valid Data for.\n" + strerrmsg);
        document.getElementById( "usrctrlSupplier_id").value = "";
        document.getElementById( "usrctrlSupplier_txtsearch").value = "";
        return false;
    }
    else
        return true;
}

//Ramakrishnan 17-Sep-2011
function fnSupplierValidate() {
    

    fnElements();
    var strmsg =""
    if (DDlGST.value == -1) {
        strmsg="GST\n"
    }
   
    if (DDlTds.value == -1) {
        strmsg+="TDS\n"
    }
 
    if (DDlType.value == -1) {
        strmsg += "Type\n"
    }
   
    if (strmsg != "") {
        alert("Enter Follwoing data\n" + strmsg);
        return false
    }

    if (trimAll(document.getElementById( "usrctrlSupplier_id").value) == "" || trimAll(document.getElementById( "usrctrlSupplier_id").value) == "0") {
        btnNew.value = "New";
        hidSupplierID.value = "";
        hidSupplierName.value = "";
        txtGSTNO.value = "";
        //if (trimAll(document.getElementById("usrctrlSupplier_txtsearch").value) != "") {
        //    postBackHiddenField("hidSupplierclear");

        //}
       
    }
    else
        btnNew.value = "View"
}


//function fnGSTChange() {
//    
//    if (DDlGST.value == 1) {
//        pnlsupplier.classList.remove("hiddencol");

//        pnlsupplier.classList.add("viscol");
//    }
//    else {
//        pnlsupplier.classList.remove("viscol");

//        pnlsupplier.classList.add("hiddencol");
//    }
//}


function fnTypeChange() {
    if (DDlType.value == 1) {
        if (pnlsupplier.classList.contains("hiddencol")) {
            pnlsupplier.classList.remove("hiddencol");
            pnlsupplier.classList.add("viscol");
        }     
    }
    else {
        if (DDlGST.value == 2) {
            pnlsupplier.classList.remove("viscol");

            pnlsupplier.classList.add("hiddencol");
        }
    }
}



//function fnVhClassChange() {
//    fnElements();
//    
//    if (ddlVochClass.value != 1) {
   

//        pnlfields.classList.remove("hiddencol");
//        pnlfields.classList.add("viscol");


//        fnElements();
//        hidPVCreditAmt.Value = ""
//        hidPVdebitAmt.Value = ""
//        hidTDSCreditAmt.Value = ""
//        hidTDSdebitAmt.Value = ""
//        hidCreditAmt.Value = ""
//        hiddebitAmt.Value = ""
//        txt_Supplier.value = ""
//        txt_Supplierid.value = ""
//        hidSupplierID.value = ""
//        hidSupplierName.value = ""
//        pnlfields.classList.remove("viscol");
//        pnlfields.classList.add("hiddencol");
//        pnlsupplier.classList.remove("viscol");
//        pnlsupplier.classList.add("hiddencol");
//        pnltdslbl.classList.remove("viscol");
//        pnltdslbl.classList.add("hiddencol");
//        PnlPVLinklbl.classList.remove("viscol");
//        PnlPVLinklbl.classList.add("hiddencol");
//        DDlGST.value = -1
//        DDlGST.disabled = false
//        DDlTds.value = -1
//        DDlTds.disabled = false
//        DDlType.value = -1
//        DDlType.disabled = false
      

//        txtGSTNO.value = ""
//        txtnar.value = ""
//        txtRef.value = ""
//        cboTemplate.value = -1




//        return true
//    }
//    else {
//        pnlfields.classList.remove("viscol");
//        pnlfields.classList.add("hiddencol");
//        pnlsupplier.classList.remove("viscol");
//        pnlsupplier.classList.add("hiddencol");
//        pnltdslbl.classList.remove("viscol");
//        pnltdslbl.classList.add("hiddencol");
//        PnlPVLinklbl.classList.remove("viscol");
//        PnlPVLinklbl.classList.add("hiddencol");
        


//        fnElements();
//        hidPVCreditAmt.Value = ""
//        hidPVdebitAmt.Value = ""
//        hidTDSCreditAmt.Value = ""
//        hidTDSdebitAmt.Value = ""
//        hidCreditAmt.Value = ""
//        hiddebitAmt.Value = ""
//        txt_Supplier.value = ""
//        txt_Supplierid.value = ""
//        hidSupplierID.value = ""
//        hidSupplierName.value = ""
//        pnlfields.classList.remove("viscol");
//        pnlfields.classList.add("hiddencol");
//        pnlsupplier.classList.remove("viscol");
//        pnlsupplier.classList.add("hiddencol");
//        pnltdslbl.classList.remove("viscol");
//        pnltdslbl.classList.add("hiddencol");
//        PnlPVLinklbl.classList.remove("viscol");
//        PnlPVLinklbl.classList.add("hiddencol");
//        DDlGST.value = -1
//        DDlGST.disabled = false
//        DDlTds.value = -1
//        DDlTds.disabled = false
//        DDlType.value = -1
//        DDlType.disabled = false
       

//        txtGSTNO.value = ""
//        txtnar.value = ""
//        txtRef.value = ""
//        cboTemplate.value = -1
//        return true
//    }
//}

function fnledgerValidate(ctrl) {
    
    fnElements();
    txt_Param = document.getElementById(ctrl.webfnparam);
    
    if (cboVoucherType.value == "-1")
    {
        alert("Select Voucher Type")
        return false;
    }
    else
    {
        var strsplit = cboVoucherType.value;
        var strvtype = strsplit.split(":");
        var ddACType_Id = 1;
        txt_Param.value = "," + ddACType_Id + "," + strvtype[0];
        
    }
}

//function showToast(msg) {
//    var toast = document.createElement("div");
//    toast.innerText = msg;
//    toast.style.position = "fixed";
//    toast.style.bottom = "20px";
//    toast.style.right = "20px";
//    toast.style.background = "#333";
//    toast.style.color = "#fff";
//    toast.style.padding = "10px 20px";
//    toast.style.borderRadius = "5px";
//    document.body.appendChild(toast);

//    setTimeout(function () {
//        toast.remove();
//    }, 3000);
//}

var currentToast = null;
function showToast(msg) {
    var toast = document.createElement("div");
    toast.innerHTML = msg;

    toast.style.position = "fixed";
    toast.style.top = "20px";              // moved to top
    toast.style.left = "50%";
    toast.style.transform = "translateX(-50%)"; // center horizontally
    toast.style.background = "#d9534f";    // red background
    toast.style.color = "#fff";            // white text
    toast.style.padding = "12px 25px";
    toast.style.borderRadius = "5px";
    toast.style.fontSize = "14px";
    toast.style.zIndex = "9999";
    toast.style.boxShadow = "0 2px 6px rgba(0,0,0,0.2)";

    document.body.appendChild(toast);
    currentToast = toast;
    setTimeout(function () {
        if (toast && toast.parentNode) {
            toast.parentNode.removeChild(toast);
        }
    }, 4000);
}


function hideToast() {
    if (currentToast && currentToast.parentNode) {
        currentToast.parentNode.removeChild(currentToast);
    }
    currentToast = null; // always reset
}
function creditledgerselected(ctrl) {
    

    txtLedger_ID = document.getElementById(ctrl.id).value;
    var ledgerid = txtLedger_ID.split(":")
    var gvwLeaddays = document.getElementById( "gvwCredit")
    //   var gridcontent = "ctl00_ctl00_ASPxSplitter1_Content_ContentSplitter_MainContent_ASPxSplitter1_"
    var txttotval
   var creditledger
    if (gvwLeaddays.rows.length < 10) {
        creditledger = document.getElementById("gvwCredit_ctl0" + gvwLeaddays.rows.length + "_usrctrlcreditledgers_id");
        txttotval = document.getElementById("gvwCredit_ctl0" + gvwLeaddays.rows.length + "_lblTotvalue");
    }
    else {
        creditledger = document.getElementById("gvwCredit_ctl" + gvwLeaddays.rows.length + "__usrctrlcreditledgers_id");
        txttotval = document.getElementById("gvwCredit_ctl" + gvwLeaddays.rows.length + "_lblTotvalue");

    }

    var hidTotdaysValue = document.getElementById("hidCreditAmt");
    if (gvwLeaddays.rows.length > 3) {
        for (inti = 1; inti <= gvwLeaddays.rows.length - 2; inti++) {

            if (inti > 0) {
                if ((inti) < 10)
                    strPrefix =  "gvwCredit_ctl0";
                else
                    strPrefix =  "gvwCredit_ctl";

                var txtledgderid = document.getElementById(strPrefix + (inti) + "_usrctrlcreditledgers_id");
                var txtRequiresBR = document.getElementById(strPrefix + (inti) + "_txtRequiresBR");

                if (txtledgderid != null) {
                    if (txtledgderid.value == ledgerid[0]) {
                        //  alert("Ledger Duplication")
                        showToast("Ledger Duplication")

                        var ledgername = document.getElementById(ctrl.txt);
                        ledgername.value = "";
                        return false;
                    }
                    else {
                        // Correct selection → hide toast
                        hideToast();
                    }
                }

                if (txtRequiresBR != null && txtRequiresBR.value!="0") {
                    if (txtRequiresBR.value == ledgerid[2]) {
                        //  alert(" Only One Bill Reference Ledger is allowed ")
                        showToast("Only One Bill Reference Ledger is allowed!");
                      
                        var ledgername = document.getElementById(ctrl.txt);
                        ledgername.value = "";
                        return false;
                    }
                    else {
                        // Correct selection → hide toast
                        hideToast();
                    }
                }

            }
        }
    }
   
    hidCreditLadgerName.value = document.getElementById(ctrl.txt).value;
    hidCreditLadgerId.value = parseFloat(ledgerid[0]);
    HidcreditBR.value = parseFloat(ledgerid[2]);


     //RESET AMOUNT OF CURRENT ROW
    var ctrlId = ctrl.id;
    var rowMatch = ctrlId.match(/gvwCredit_ctl(\d+)_/);
    var rowIndex 
    if (rowMatch) {
        rowIndex = parseInt(rowMatch[1], 10);

        var prefix = rowIndex < 10 ? "gvwCredit_ctl0" : "gvwCredit_ctl";

        var txtAmount = document.getElementById(prefix + rowIndex + "_txtAmount");

        if (txtAmount) {
            txtAmount.value = "0";
        }
    }
    var total = 0;
    if (gvwLeaddays.rows.length > 3) {
        for (inti = 1; inti <= gvwLeaddays.rows.length - 1; inti++) {

            if (inti > 0) {
                if ((inti) < 10)
                    strPrefix = "gvwCredit_ctl0";
                else
                    strPrefix = "gvwCredit_ctl";
                var txtAmount = document.getElementById(strPrefix + (inti) + "_txtAmount");

                if (txtAmount != null && txtAmount.value.trim() != "") {
                    var val = parseFloat(txtAmount.value);

                    if (!isNaN(val)) {
                        total += val;
                    }
                    else {
                        return;
                    }
                }
            }
        }
    }
    txttotval.innerText = 0;
    txttotval.innerText = total.toFixed(2);
    hidTotdaysValue.value = total.toFixed(2);
    var gid = document.getElementById("hidGID").value;
    updateLedgerSession(gid, rowIndex, hidCreditLadgerId.value, hidCreditLadgerName.value, HidcreditBR.value);
}

    function updateLedgerSession(gid, rowIndex, ledgerId, ledgerName,RequiresBR) {

        fetch("PDFViewer.aspx/UpdateCreditLedgerRow", {
            method: "POST",
            headers: {
                "Content-Type": "application/json; charset=utf-8"
            },
            body: JSON.stringify({
                gid: gid,
                rowIndex: rowIndex,
                ledgerId: ledgerId,
                ledgerName: ledgerName,
                RequiresBR: RequiresBR
            })
        })
        .then(function (res) {

            if (!res.ok) {
                throw new Error("HTTP Error: " + res.status);
            }

            return res.text();   // ✅ use text first (safe)
        })
        .then(function (text) {

            console.log("RAW RESPONSE:", text); // 🔍 DEBUG

            try {
                var data = JSON.parse(text);   // ✅ manually parse

                if (data.d) {
                    console.log("Row updated:", data.d);
                } else {
                    console.log("Parsed:", data);
                }

            } catch (e) {
                console.error("Invalid JSON response:", text);
            }

        })
        .catch(function (err) {
            console.error("Fetch Error:", err);
        });

    }




function fnDebitledgerValidate(ctrl) {
    
    fnElements()
    txt_Param = document.getElementById(ctrl.webfnparam);

    if (cboVoucherType.value == "-1") {
        alert("Select Voucher Type")
        return false;
    }
    else {
        var strsplit = cboVoucherType.value;
        var strvtype = strsplit.split(":");
        var ddACType_Id = 2;
        txt_Param.value = "," + ddACType_Id + "," + strvtype[0];

    }
}



function Debitledgerselected(ctrl) {
    

    txtLedger_ID = document.getElementById(ctrl.id).value;
    var ledgerid = txtLedger_ID.split(":")
    var gvwLeaddays = document.getElementById("gvwDebit")
    //   var gridcontent = "ctl00_ctl00_ASPxSplitter1_Content_ContentSplitter_MainContent_ASPxSplitter1_"
    var txttotval
    var Debitledger

    if (gvwLeaddays.rows.length < 10) {
        Debitledger = document.getElementById("gvwDebit_ctl0" + gvwLeaddays.rows.length + "_usrctrldebitledgers_id");
        txttotval = document.getElementById("gvwDebit_ctl0" + gvwLeaddays.rows.length + "_lblTotvalue");
    }
    else {
        Debitledger = document.getElementById("gvwDebit_ctl" + gvwLeaddays.rows.length + "__usrctrldebitledgers_id");
        txttotval = document.getElementById("gvwDebit_ctl" + gvwLeaddays.rows.length + "_lblTotvalue");


    }

    if (gvwLeaddays.rows.length >= 3) {
        for (inti = 1; inti <= gvwLeaddays.rows.length - 2; inti++) {

            if (inti > 0) {
                if ((inti) < 10)
                    strPrefix = "gvwDebit_ctl0";
                else
                    strPrefix = "gvwDebit_ctl";

                var txtledgderid = document.getElementById(strPrefix + (inti) + "_usrctrldebitledgers_id");
                var txtRequiresBR = document.getElementById(strPrefix + (inti) + "_txtdebitRequiresBR");
                var isDuplicateAlertShown = false;
                if (txtledgderid != null) {
                    if (txtledgderid.value == ledgerid[0]) {
                        if (!isDuplicateAlertShown) {

                            isDuplicateAlertShown = true;

                            //alert("Ledger Duplication")
                            showToast("Ledger Duplication")
                            var ledgername = document.getElementById(ctrl.txt);
                            ledgername.value = "";
                            //if (!isDuplicateAlertShown) {

                            //    isDuplicateAlertShown = true;

                                return false;
                            //}
                        }
                    }
                    else {
                        // Correct selection → hide toast
                        hideToast();
                    }


                    if (txtRequiresBR != null && txtRequiresBR.value != 0) {
                        if (txtRequiresBR.value == ledgerid[2]) {
                            //alert(" Only One Bill Reference Ledger is allowed ")
                            showToast(" Only One Bill Reference Ledger is allowed ")
                            var ledgername = document.getElementById(ctrl.txt);
                            ledgername.value = "";
                            return false;
                        }
                    }
                    else {
                        // Correct selection → hide toast
                        hideToast();
                    }

                }
            }
        }
    }
            hidDebitLadgerName.value = document.getElementById(ctrl.txt).value;
            hidDebitLadgerId.value = ledgerid[0];
            hiddebitBR.value = ledgerid[2];
            // RESET AMOUNT OF CURRENT ROW
            var ctrlId = ctrl.id;
            var rowMatch = ctrlId.match(/gvwDebit_ctl(\d+)_/);
            var rowIndex
            if (rowMatch) {
                rowIndex = parseInt(rowMatch[1], 10);

                var prefix = rowIndex < 10 ? "gvwDebit_ctl0" : "gvwDebit_ctl";

                var txtAmount = document.getElementById(prefix + rowIndex + "_txtdebitAmount");

                if (txtAmount) {
                    txtAmount.value = "0";
                }
            }


            var total = 0;
            var hidTotdaysValue = document.getElementById("hiddebitAmt");

            for (inti = 1; inti <= gvwLeaddays.rows.length - 1; inti++) {

                if (inti > 0) {
                    if ((inti) < 10)
                        strPrefix = "gvwDebit_ctl0";
                    else
                        strPrefix = "gvwDebit_ctl";

                    var txtAmount = document.getElementById(strPrefix + (inti) + "_txtdebitAmount");
                 
                    if (txtAmount != null && txtAmount.value != "" && txtAmount.value != "0") {

                    

                        if (txtAmount != null && txtAmount.value.trim() != "") {
                            var val = parseFloat(txtAmount.value);

                            if (!isNaN(val)) {
                                total += val;
                            }
                            else {
                                return;
                            }
                        }
                    }
                }
            }
            txttotval.innerText = 0;
            txttotval.innerText = total.toFixed(2);
            hidTotdaysValue.value = total.toFixed(2);

            var gid = document.getElementById("hidGID").value;
            updateDebitLedgerSession(gid, rowIndex, hidDebitLadgerId.value, hidDebitLadgerName.value, hiddebitBR.value);
        }
    


function updateDebitLedgerSession(gid, rowIndex, ledgerId, ledgerName, RequiresBR) {

    fetch("PDFViewer.aspx/UpdatedebitLedgerRow", {
        method: "POST",
        headers: {
            "Content-Type": "application/json; charset=utf-8"
        },
        body: JSON.stringify({
            gid: gid,
            rowIndex: rowIndex,
            ledgerId: ledgerId,
            ledgerName: ledgerName,
            RequiresBR: RequiresBR

        })
    })
    .then(function (res) {

        if (!res.ok) {
            throw new Error("HTTP Error: " + res.status);
        }

        return res.text();   // ✅ use text first (safe)
    })
    .then(function (text) {

        console.log("RAW RESPONSE:", text); // 🔍 DEBUG

        try {
            var data = JSON.parse(text);   // ✅ manually parse

            if (data.d) {
                console.log("Row updated:", data.d);
            } else {
                console.log("Parsed:", data);
            }

        } catch (e) {
            console.error("Invalid JSON response:", text);
        }

    })
    .catch(function (err) {
        console.error("Fetch Error:", err);
    });

}




///////////////////////Payment Voucher Link//////////////////////////


function fnPVDebitledgerValidate(ctrl) {
    
    fnElements()
    txt_Param = document.getElementById(ctrl.webfnparam);

    if (cboVoucherType.value == "-1") {
        alert("Select Voucher Type")
        return false;
    }
    else {
        var strsplit = cboVoucherType.value;
        var strvtype = strsplit.split(":");
        var ddACType_Id = 2;
        txt_Param.value = "," + ddACType_Id + "," + strvtype[0];

    }
}



function PVDebitledgerselected(ctrl) {
    

    txtLedger_ID = document.getElementById(ctrl.id).value;
    var ledgerid = txtLedger_ID.split(":")
    var gvwLeaddays = document.getElementById( "gvPVdebit")
    //   var gridcontent = "ctl00_ctl00_ASPxSplitter1_Content_ContentSplitter_MainContent_ASPxSplitter1_"
    var txttotval
    if (gvwLeaddays.rows.length < 10) {
        txttotval = document.getElementById("gvPVdebit_ctl0" + gvwLeaddays.rows.length + "_usrctrlPVdebitledgers_id");
    }
    else {
        txttotval = document.getElementById("gvPVdebit_ctl" + gvwLeaddays.rows.length + "__usrctrlPVdebitledgers_id");

    }

    if (gvwLeaddays.rows.length > 3) {
        for (inti = 1; inti <= gvwLeaddays.rows.length - 2; inti++) {

            if (inti > 0) {
                if ((inti) < 10)
                    strPrefix =  "gvPVdebit_ctl0";
                else
                    strPrefix =  "gvPVdebit_ctl";

                var txtledgderid = document.getElementById(strPrefix + (inti) + "_usrctrlPVdebitledgers_id");

                if (txtledgderid != null) {
                    if (txtledgderid.value == ledgerid[0]) {
                       // alert("Ledger Duplication")
                        showToast("Ledger Duplication")
                        var ledgername = document.getElementById(ctrl.txt);
                        ledgername.value = "";
                        
                        return false;
                    }
                    else {
                        // Correct selection → hide toast
                        hideToast();
                    }
                }
            }
        }
    }

    hidPVDebitLadgerName.value = document.getElementById(ctrl.txt).value;
    hidPVDebitLadgerId.value = parseFloat(ledgerid[0]);
}


function fnPVledgerValidate(ctrl) {
    
    fnElements()
    txt_Param = document.getElementById(ctrl.webfnparam);
    var hidPaymentvouchertypeid = document.getElementById("hidPaymentvouchertypeid")
    var hidtdspayabletypeid = document.getElementById("hidtdspayabletypeid")
    //if (cboVoucherType.value == "-1") {
    //    alert("Select Voucher Typee")
    //    return false;
    //}
    //else {
        var strsplit = cboVoucherType.value;
        var strvtype = strsplit.split(":");
        var ddACType_Id = 1;
        var vJounaltype = hidtdspayabletypeid.value

        var vtype = hidPaymentvouchertypeid.value
        txt_Param.value = "," + ddACType_Id + "," + vJounaltype + "," + vtype;

    //}
}


function PVcreditledgerselected(ctrl) {
    

    txtLedger_ID = document.getElementById(ctrl.id).value;
    var ledgerid = txtLedger_ID.split(":")
    var gvwLeaddays = document.getElementById( "gvPVCredit")
    //   var gridcontent = "ctl00_ctl00_ASPxSplitter1_Content_ContentSplitter_MainContent_ASPxSplitter1_"
    var txttotval
    var pvcreditledger
    if (gvwLeaddays.rows.length < 10) {
        pvcreditledger = document.getElementById("gvPVCredit_ctl0" + gvwLeaddays.rows.length + "_usrctrlPVcreditledgers_id");
        txttotval = document.getElementById("gvPVCredit_ctl0" + gvwLeaddays.rows.length + "_lblTotvalue");
    }
    else {
        pvcreditledger = document.getElementById("gvPVCredit_ctl" + gvwLeaddays.rows.length + "__usrctrlPVcreditledgers_id");
        txttotval = document.getElementById("gvPVCredit_ctl" + gvwLeaddays.rows.length + "_lblTotvalue");
    }

    if (gvwLeaddays.rows.length > 3) {
        for (inti = 1; inti <= gvwLeaddays.rows.length - 2; inti++) {

            if (inti > 0) {
                if ((inti) < 10)
                    strPrefix =  "gvPVCredit_ctl0";
                else
                    strPrefix =  "gvPVCredit_ctl";

                var txtledgderid = document.getElementById(strPrefix + (inti) + "_usrctrlPVcreditledgers_id");
                var txtRequiresBR = document.getElementById(strPrefix + (inti) + "_txtPVcreditRequiresBR");

                if (txtledgderid != null) {
                    if (txtledgderid.value == ledgerid[0]) {
                       // alert("Ledger Duplication")
                        showToast("Ledger Duplication")
                        var ledgername = document.getElementById(ctrl.txt);
                        ledgername.value = "";
                      
                        return false;
                    }
                    else {
                        // Correct selection → hide toast
                        hideToast();
                    }
                }

                if (txtRequiresBR != null && txtRequiresBR.value != "0") {
                    if (txtRequiresBR.value == ledgerid[2]) {
                        //alert(" Only One Bill Reference Ledger is allowed ")
                        showToast(" Only One Bill Reference Ledger is allowed ")
                        var ledgername = document.getElementById(ctrl.txt);
                        ledgername.value = "";
                        return false;
                    }
                }
                else {
                    // Correct selection → hide toast
                    hideToast();
                }
            }
        }
    }

    hidPVCreditLadgerName.value = document.getElementById(ctrl.txt).value;
    hidPVCreditLadgerId.value = parseFloat(ledgerid[0]);
    HidPVCreditBR.value = ledgerid[2];



        var ctrlId = ctrl.id;
        var rowMatch = ctrlId.match(/gvPVCredit_ctl(\d+)_/);
        var rowIndex
        if (rowMatch) {
            rowIndex = parseInt(rowMatch[1], 10);

            var prefix = rowIndex < 10 ? "gvPVCredit_ctl0" : "gvPVCredit_ctl";

            var txtAmount = document.getElementById(prefix + rowIndex + "_txtAmount");

            //if (txtAmount) {
            //    txtAmount.value = "0";
            //}
        }


var total = 0;
var hidTotdaysValue = document.getElementById("hidPVCreditAmt");
for (inti = 1; inti <= gvwLeaddays.rows.length - 1; inti++) {

    if (inti > 0) {
        if ((inti) < 10)
            strPrefix = "gvPVCredit_ctl0";
        else
            strPrefix = "gvPVCredit_ctl";

        var txtAmount = document.getElementById(strPrefix + (inti) + "_txtAmount");

        var _txtLedgerId = document.getElementById(strPrefix + (inti) + "_usrctrlPVcreditledgers_txtsearch");

       

          

            if (txtAmount != null && txtAmount.value.trim() != "") {
                var val = parseFloat(txtAmount.value);

                if (!isNaN(val)) {
                    total += val;
                }
                else {
                    return;
                }
            }
        
    }
}
txttotval.innerText = 0;
txttotval.innerText = total.toFixed(2);
hidTotdaysValue.value = total.toFixed(2);
var gid = document.getElementById("hidGID").value;
updatePVLedgerSession(gid, rowIndex, hidPVCreditLadgerId.value, hidPVCreditLadgerName.value, HidPVCreditBR.value, ledgerid[1]);
}

function updatePVLedgerSession(gid, rowIndex, ledgerId, ledgerName,RequiresBR,FA_LedgerTypeID) {

    fetch("PDFViewer.aspx/UpdatePVCreditLedgerRow", {
        method: "POST",
        headers: {
            "Content-Type": "application/json; charset=utf-8"
        },
        body: JSON.stringify({
            gid: gid,
            rowIndex: rowIndex,
            ledgerId: ledgerId,
            ledgerName: ledgerName,
            RequiresBR: RequiresBR,
            FA_LedgerTypeID: FA_LedgerTypeID


        })
    })
    .then(function (res) {

        if (!res.ok) {
            throw new Error("HTTP Error: " + res.status);
        }

        return res.text();   // ✅ use text first (safe)
    })
    .then(function (text) {

        console.log("RAW RESPONSE:", text); // 🔍 DEBUG

        try {
            var data = JSON.parse(text);   // ✅ manually parse

            if (data.d) {
                console.log("Row updated:", data.d);
            } else {
                console.log("Parsed:", data);
            }

        } catch (e) {
            console.error("Invalid JSON response:", text);
        }

    })
    .catch(function (err) {
        console.error("Fetch Error:", err);
    });

}
function fnPVAmountchange(result) {

    

    var gvwLeaddays = document.getElementById( "gvPVCredit")
    //   var gridcontent = "ctl00_ctl00_ASPxSplitter1_Content_ContentSplitter_MainContent_ASPxSplitter1_"
    var txttotval
    if (gvwLeaddays.rows.length < 10) {
        txttotval = document.getElementById("gvPVCredit_ctl0" + gvwLeaddays.rows.length + "_lblTotvalue");
    }
    else {
        txttotval = document.getElementById("gvPVCredit_ctl" + gvwLeaddays.rows.length + "_lblTotvalue");

    }

    var total = 0;
    var hidTotdaysValue = document.getElementById( "hidPVCreditAmt");

   
    for (inti = 1; inti <= gvwLeaddays.rows.length - 1; inti++) {

        if (inti > 0) {
            if ((inti) < 10)
                strPrefix =  "gvPVCredit_ctl0";
            else
                strPrefix =  "gvPVCredit_ctl";

            var txtAmount = document.getElementById(strPrefix + (inti) + "_txtAmount");

            var _txtLedgerId = document.getElementById(strPrefix + (inti) + "_usrctrlPVcreditledgers_txtsearch");

            if (txtAmount != null && txtAmount.value != "" && txtAmount.value != "0") {

                if (_txtLedgerId != null && _txtLedgerId.value == "") {
                  //  alert("Select Ledger");
                    showToast("Select Ledger");
                  //  txtAmount.value = "";
                    return;
                }
                else {
                    // Correct selection → hide toast
                    hideToast();
                }

                if (txtAmount != null && txtAmount.value.trim() != "") {
                    var val = parseFloat(txtAmount.value);

                    if (!isNaN(val)) {
                        total += val;
                    }
                    else {
                        return;
                    }
                }
            }
        }
    }
   // txttotval.innerText = 0;
    txttotval.innerText = total.toFixed(2);
    hidTotdaysValue.value = total.toFixed(2);
}

function fnPVAmountDebitchange(result) {

    

    var gvwLeaddays = document.getElementById( "gvPVdebit")
    //   var gridcontent = "ctl00_ctl00_ASPxSplitter1_Content_ContentSplitter_MainContent_ASPxSplitter1_"
    var txttotval
    if (gvwLeaddays.rows.length < 10) {
        txttotval = document.getElementById("gvPVdebit_ctl0" + gvwLeaddays.rows.length + "_lblTotvalue");
    }
    else {
        txttotval = document.getElementById("gvPVdebit_ctl" + gvwLeaddays.rows.length + "_lblTotvalue");

    }

    var total = 0;
    var hidTotdaysValue = document.getElementById( "hidPVdebitAmt");

    txttotval.innerText = 0;
    for (inti = 1; inti <= gvwLeaddays.rows.length - 1; inti++) {

        if (inti > 0) {
            if ((inti) < 10)
                strPrefix =  "gvPVdebit_ctl0";
            else
                strPrefix =  "gvPVdebit_ctl";

            var txtAmount = document.getElementById(strPrefix + (inti) + "_txtdebitAmount");


            if (txtAmount != null && txtAmount.value.trim() != "") {
                var val = parseFloat(txtAmount.value);

                if (!isNaN(val)) {
                    total += val;
                }
                else {
                    return;
                }
            }
        }
    }

    txttotval.innerText = total.toFixed(2);
    hidTotdaysValue.value = total.toFixed(2);
}


///////////////////////Payment Voucher Link//////////////////////////



///////////////////////TDS Voucher Link//////////////////////////


function fnTDSDebitledgerValidate(ctrl) {
    
    fnElements();
    txt_Param = document.getElementById(ctrl.webfnparam);

    if (cboVoucherType.value == "-1") {
        alert("Select Voucher Typee")
        return false;
    }
    else {
        var strsplit = cboVoucherType.value;
        var strvtype = strsplit.split(":");
        var ddACType_Id = 2;
        txt_Param.value = "," + ddACType_Id + "," + strvtype[0];

    }
}



function TDSDebitledgerselected(ctrl) {
    

    txtLedger_ID = document.getElementById(ctrl.id).value;
    var ledgerid = txtLedger_ID.split(":")
    var gvwLeaddays = document.getElementById( "gvwTDSdebit")
    //   var gridcontent = "ctl00_ctl00_ASPxSplitter1_Content_ContentSplitter_MainContent_ASPxSplitter1_"
    var txttotval
    if (gvwLeaddays.rows.length < 10) {
        txttotval = document.getElementById("gvwTDSdebit_ctl0" + gvwLeaddays.rows.length + "_usrctrlTDSdebitledgers_id");
    }
    else {
        txttotval = document.getElementById("gvwTDSdebit_ctl" + gvwLeaddays.rows.length + "__usrctrlTDSdebitledgers_id");

    }

    if (gvwLeaddays.rows.length > 3) {
        for (inti = 1; inti <= gvwLeaddays.rows.length - 2; inti++) {

            if (inti > 0) {
                if ((inti) < 10)
                    strPrefix =  "gvwTDSdebit_ctl0";
                else
                    strPrefix =  "gvwTDSdebit_ctl";

                var txtledgderid = document.getElementById(strPrefix + (inti) + "_usrctrlTDSdebitledgers_id");
                var isDuplicateAlertShown = false;
                if (txtledgderid != null) {
                    if (txtledgderid.value == ledgerid[0]) {
                      
                        //alert("Ledger Duplication")
                        showToast("Select Ledger");
                        var ledgername = document.getElementById(ctrl.txt);
                        ledgername.value = "";
                        break;
                        return false;
                    }
                    else {
                        // Correct selection → hide toast
                        hideToast();
                    }
                }
            }
        }
    }

    hidTDSDebitLadgerName.value = document.getElementById(ctrl.txt).value;
    hidTDSDebitLadgerId.value = parseFloat(ledgerid[0]);
}


function fnTDSledgerValidate(ctrl) {
    
    fnElements();
    txt_Param = document.getElementById(ctrl.webfnparam);

    if (cboVoucherType.value == "-1") {
        alert("Select Voucher Typee")
        return false;
    }
    else {
        var strsplit = cboVoucherType.value;
        var strvtype = strsplit.split(":");
        var ddACType_Id = 1;
        txt_Param.value = "," + ddACType_Id + "," + strvtype[0];

    }
}


function TDScreditledgerselected(ctrl) {
    

    txtLedger_ID = document.getElementById(ctrl.id).value;
    var ledgerid = txtLedger_ID.split(":")
    var gvwLeaddays = document.getElementById( "gvwTDSCredit")
    //   var gridcontent = "ctl00_ctl00_ASPxSplitter1_Content_ContentSplitter_MainContent_ASPxSplitter1_"
    var txttotval
    if (gvwLeaddays.rows.length < 10) {
        txttotval = document.getElementById("gvwTDSCredit_ctl0" + gvwLeaddays.rows.length + "_usrctrlTDScreditledgers_id");
    }
    else {
        txttotval = document.getElementById("gvwTDSCredit_ctl" + gvwLeaddays.rows.length + "__usrctrlTDScreditledgers_id");

    }

    if (gvwLeaddays.rows.length > 3) {
        for (inti = 1; inti <= gvwLeaddays.rows.length - 2; inti++) {

            if (inti > 0) {
                if ((inti) < 10)
                    strPrefix =  "gvwTDSCredit_ctl0";
                else
                    strPrefix =  "gvwTDSCredit_ctl";

                var txtledgderid = document.getElementById(strPrefix + (inti) + "_usrctrlTDScreditledgers_id");

                if (txtledgderid != null) {
                    if (txtledgderid.value == ledgerid[0]) {
                       // alert("Ledger Dupication")
                        showToast("Ledger Dupication")
                        var ledgername = document.getElementById(ctrl.txt);
                        ledgername.value = "";
                        break;
                        return false;
                    }
                    else {
                        // Correct selection → hide toast
                        hideToast();
                    }
                }
            }
        }
    }

    hidTDSCreditLadgerName.value = document.getElementById(ctrl.txt).value;
    hidTDSCreditLadgerId.value = parseFloat(ledgerid[0]);
}


function fnTDSAmountchange(result) {

    

    var gvwLeaddays = document.getElementById( "gvwTDSCredit")
    //   var gridcontent = "ctl00_ctl00_ASPxSplitter1_Content_ContentSplitter_MainContent_ASPxSplitter1_"
    var txttotval
    if (gvwLeaddays.rows.length < 10) {
        txttotval = document.getElementById("gvwTDSCredit_ctl0" + gvwLeaddays.rows.length + "_lblTotvalue");
    }
    else {
        txttotval = document.getElementById("gvwTDSCredit_ctl" + gvwLeaddays.rows.length + "_lblTotvalue");

    }

    var total = 0;
    var hidTotdaysValue = document.getElementById( "hidTDSCreditAmt");

    txttotval.innerText = 0;
    for (inti = 1; inti <= gvwLeaddays.rows.length - 1; inti++) {

        if (inti > 0) {
            if ((inti) < 10)
                strPrefix =  "gvwTDSCredit_ctl0";
            else
                strPrefix =  "gvwTDSCredit_ctl";

            var txtAmount = document.getElementById(strPrefix + (inti) + "_txtAmount");


            if (txtAmount != null && txtAmount.value.trim() != "") {
                var val = parseFloat(txtAmount.value);

                if (!isNaN(val)) {
                    total += val;
                }
                else {
                    return;
                }
            }
        }
    }

    txttotval.innerText = total.toFixed(2);
    hidTotdaysValue.value = total.toFixed(2);
}

function fnTDSAmountDebitchange(result) {

    

    var gvwLeaddays = document.getElementById( "gvwTDSdebit")
    //   var gridcontent = "ctl00_ctl00_ASPxSplitter1_Content_ContentSplitter_MainContent_ASPxSplitter1_"
    var txttotval
    if (gvwLeaddays.rows.length < 10) {
        txttotval = document.getElementById("gvwTDSdebit_ctl0" + gvwLeaddays.rows.length + "_lblTotvalue");
    }
    else {
        txttotval = document.getElementById("gvwTDSdebit_ctl" + gvwLeaddays.rows.length + "_lblTotvalue");

    }

    var total = 0;
    var hidTotdaysValue = document.getElementById( "hidTDSdebitAmt");

    txttotval.innerText = 0;
    for (inti = 1; inti <= gvwLeaddays.rows.length - 1; inti++) {

        if (inti > 0) {
            if ((inti) < 10)
                strPrefix =  "gvwTDSdebit_ctl0";
            else
                strPrefix =  "gvwTDSdebit_ctl";

            var txtAmount = document.getElementById(strPrefix + (inti) + "_txtdebitAmount");


            if (txtAmount != null && txtAmount.value.trim() != "") {
                var val = parseFloat(txtAmount.value);

                if (!isNaN(val)) {
                    total += val;
                }
                else {
                    return;
                }
            }
        }
    }

    txttotval.innerText = total.toFixed(2);
    hidTotdaysValue.value = total.toFixed(2);
}


///////////////////////TDS Voucher Link//////////////////////////






let scale = 1;

function zoomIn() {
    scale = Math.min(scale + 0.1, 3); // max zoom
    applyZoom();
}

function zoomOut() {
    scale = Math.max(scale - 0.1, 0.5); // min zoom
    applyZoom();
}

function applyZoom() {
    //document.getElementById("pdfContainer").style.transform =
    //    "scale(" + scale + ")";
    document.getElementById( "pdfWrapper").style.transform =
     "scale(" + scale + ")";
}



//function fnTDSChange() {

//    
//    fnElements();
//    if (DDlTds.value != 1) {
//        pnltdslbl.classList.remove("viscol");
       
//        pnltdslbl.classList.add("hiddencol");

//    }
//    else {
//        if (hidSupplierID.value != "") {
//            pnltdslbl.classList.remove("hiddencol");
//            pnltdslbl.classList.add("viscol");
//        }
      
//    }
//}

function fnclear() {
    
    fnElements();
    hidPVCreditAmt.Value = ""
    hidPVdebitAmt.Value = ""
    hidTDSCreditAmt.Value = ""
    hidTDSdebitAmt.Value = ""
    hidCreditAmt.Value = ""
    hiddebitAmt.Value = ""
    txt_Supplier.value = ""
    txt_Supplierid.value = ""
    hidSupplierID.value = ""
    hidSupplierName.value=""
    pnlfields.classList.remove("viscol");
    pnlfields.classList.add("hiddencol");
    pnlsupplier.classList.remove("viscol");
    pnlsupplier.classList.add("hiddencol");
    pnltdslbl.classList.remove("viscol");
    pnltdslbl.classList.add("hiddencol");
    PnlPVLinklbl.classList.remove("viscol");
    PnlPVLinklbl.classList.add("hiddencol");
    DDlGST.value = -1
    DDlGST.disabled = false
    DDlTds.value = -1
    DDlTds.disabled = false
    DDlType.value = -1
    DDlType.disabled = false
    ddlVochClass.disabled = false
    ddlVochClass.value = -1
   
    txtGSTNO.value = ""
    txtnar.value = ""
    txtRef.value = ""
    cboTemplate.value = -1
    hiddate.value = ""
    //if (hidid.value > 0) {
    //    fnReset(btn)
    //}
   

}




Calendar.setup = function (params) {
    
    function param_default(pname, def) { if (typeof params[pname] == "undefined") { params[pname] = def; } };

    param_default("inputField", null);
    param_default("displayArea", null);
    param_default("button", null);
    param_default("eventName", "click");
    param_default("ifFormat", "y/mm/dd");
    param_default("daFormat", "y/mm/dd");
    param_default("singleClick", true);
    param_default("disableFunc", null);
    param_default("mondayFirst", false);
    param_default("align", "Bl");
    param_default("range", [1900, 2999]);
    param_default("weekNumbers", true);
    param_default("flat", null);
    param_default("flatCallback", null);
    hiddate = document.getElementById("hiddate")
    var txtdate = document.getElementById("txtDate");

    var tmp = ["inputField", "displayArea", "button"];
    for (var i in tmp) {
        if (typeof params[tmp[i]] == "string") {
            params[tmp[i]] = document.getElementById(params[tmp[i]]);
        }
    }
    if (!(params.flat || params.inputField || params.displayArea || params.button)) {
        alert("Calendar.setup:\n  Nothing to setup (no fields found).  Please check your code");
        return false;
    }

    function onSelect(cal) {
        
        if (cal.params.flat) {
            if (typeof cal.params.flatCallback == "function") {
                cal.params.flatCallback(cal);
            } else {
                alert("No flatCallback given -- doing nothing.");
            }
            return false;
        }
        if (cal.params.inputField) {
            cal.params.inputField.value = cal.date.print(cal.params.ifFormat);
            hiddate.value = cal.date.print(cal.params.ifFormat);
            //txtdate.value = cal.date.print(cal.params.ifFormat);
        }
        if (cal.params.displayArea) {
            cal.params.displayArea.innerHTML = cal.date.print(cal.params.daFormat);
        }
        if (cal.params.singleClick && cal.dateClicked) {
            cal.callCloseHandler();
        }
    };

    if (params.flat != null) {
        params.flat = document.getElementById(params.flat);
        if (!params.flat) {
            alert("Calendar.setup:\n  Flat specified but can't find parent.");
            return false;
        }
        var cal = new Calendar(params.mondayFirst, null, onSelect);
        cal.params = params;
        cal.weekNumbers = params.weekNumbers;
        cal.setRange(params.range[0], params.range[1]);
        cal.setDisabledHandler(params.disableFunc);
        cal.create(params.flat);
        cal.show();
        return false;
    }

    var triggerEl = params.button || params.displayArea || params.inputField;
    triggerEl["on" + params.eventName] = function () {
        var dateEl = params.inputField || params.displayArea;
        var dateFmt = params.inputField ? params.ifFormat : params.daFormat;
        var mustCreate = false;
        if (!window.calendar) {
            window.calendar = new Calendar(params.mondayFirst, null, onSelect, function (cal) { cal.hide(); });
            window.calendar.weekNumbers = params.weekNumbers;
            mustCreate = true;
        } else {
            window.calendar.hide();
        }
        window.calendar.setRange(params.range[0], params.range[1]);
        window.calendar.params = params;
        window.calendar.setDisabledHandler(params.disableFunc);
        window.calendar.setDateFormat(dateFmt);
        if (mustCreate) {
            window.calendar.create();
        }
        window.calendar.parseDate(dateEl.value || dateEl.innerHTML);
        window.calendar.refresh();
        window.calendar.showAtElement(params.displayArea || params.inputField, params.align);
        return false;
    };
};


/* Copyright (c) Business Objects 2006. All rights reserved. */

if (typeof bobj == 'undefined') {
    bobj = {};
}
if (typeof bobj.crv == 'undefined') {
    bobj.crv = {};
}
if (typeof bobj.crv.Calendar == 'undefined') {
    bobj.crv.Calendar = {};
}



var isDeleteConfirmed = false;

function fndelete(btn) {

    if (isDeleteConfirmed) {
        isDeleteConfirmed = false;
        return true; // Allow postback
    }

    Swal.fire({
        title: 'Are you sure to Delete?',
        text: "",
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: 'Yes, delete it!'
    }).then(function (result) {

        if (result.isConfirmed) {
            isDeleteConfirmed = true;
            btn.click();
        }
    });

    return false;   // Stop the original postback immediately
}


var isResetConfirmed = false;

function fnReset(btn) {
    if (hidid.value > 0) {
        if (isResetConfirmed) {
            isResetConfirmed = false;
            return true; // Allow postback
        }

        Swal.fire({
            title: 'Are you sure to Reset?',
            text: "",
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: 'Yes, Reset it!'
        }).then(function (result) {

            if (result.isConfirmed) {
                isResetConfirmed = true;
                btn.click();
                fnclear()
            }
        });

        return false;
    }
    else {
        fnclear()
    }// Stop the original postback immediately
}


function fnclear_voucher() {
    
    fnElements();
    hidPVCreditAmt.Value = ""
    hidPVdebitAmt.Value = ""
    hidTDSCreditAmt.Value = ""
    hidTDSdebitAmt.Value = ""
    hidCreditAmt.Value = ""
    hiddebitAmt.Value = ""
    txt_Supplier.value = ""
    txt_Supplierid.value = ""
    hidSupplierID.value = ""
    hidSupplierName.value = ""
    pnlfields.classList.remove("viscol");
    pnlfields.classList.add("hiddencol");
    pnlsupplier.classList.remove("viscol");
    pnlsupplier.classList.add("hiddencol");
    pnltdslbl.classList.remove("viscol");
    pnltdslbl.classList.add("hiddencol");
    PnlPVLinklbl.classList.remove("viscol");
    PnlPVLinklbl.classList.add("hiddencol");
    DDlGST.value = -1
    DDlGST.disabled = false
    DDlTds.value = -1
    DDlTds.disabled = false
    DDlType.value = -1
    DDlType.disabled = false
  //  ddlVochClass.disabled = false
    //ddlVochClass.value = -1

    txtGSTNO.value = ""
    txtnar.value = ""
    txtRef.value = ""
    cboTemplate.value = -1
    hiddate.value = ""
    //if (hidid.value > 0) {
    //    fnReset(btn)
    //}


}