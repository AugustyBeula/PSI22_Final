var dtEscalateDate;
var cboEscalateReason;
var cboEscalateReason;

function fnGridAddValidate(s, e) {
    var strerrmsg = "";

    gv_QEscalate.AddNewRow();
}

function fnGridUpdateValidate(s, e) {
    
    var strerrmsg = "";
    var hidCurrdate = document.getElementById("hidCurrdate");
    hidQuotationDate = document.getElementById("hidQuotationDate");

    if (dtEscalateDate.GetText() == "") {
        strerrmsg += "Date \n";
    }

    if (trimAll(dtEscalateDate.GetText()) != "" && trimAll(hidCurrdate.value) != "")
        if (fnCompareDt(dtEscalateDate.GetText(), hidCurrdate.value) == 1)
            strerrmsg += "Escalate Date should be less than or equal to Current Date\n";

    if (trimAll(dtEscalateDate.GetText()) != "" && trimAll(hidQuotationDate.value) != "")
        if (fnCompareDt(hidQuotationDate.value, dtEscalateDate.GetText()) == 1)
            strerrmsg += "Escalate Date should be greater than Quotation date\n";

    if (cboEscalatedTo.GetText() == "") {
        strerrmsg += "Escalated To \n";
    }

    if (cboEscalateReason.GetText() == "") {
        strerrmsg += "Escalated Reason \n";
    }


    if (strerrmsg !== "") {
        alert("Enter Valid Data for.\n" + strerrmsg);
        e.processOnServer = false;
    }
    else {
        gv_QEscalate.UpdateEdit();
    }
}

function ontextchangedStatus(s) {

    var hidEscalateReasonID = document.getElementById("hidEscalateReasonID");
    var hidEscalateReason = document.getElementById("hidEscalateReason");
    hidEscalateReasonID.value = s.lastSuccessValue;
    hidEscalateReason.value = s.lastSuccessText;
}


function ontextchangedExecutive(s) {

    var hidExeExecutiveID = document.getElementById("hidExeExecutiveID");
    var hidExeExecutive = document.getElementById("hidExeExecutive");
    hidExeExecutiveID.value = s.lastSuccessValue;
    hidExeExecutive.value = s.lastSuccessText;
}