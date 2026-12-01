var dtEscalateDate;
var cboEscalateReason;
var cboEscalateReason;

function fnGridAddValidate(s, e) {
    var strerrmsg = "";

    gv_Completion.AddNewRow();
}



function fnGridUpdateValidate(s, e) {
    
    var strerrmsg = "";
    var hidCurrdate = document.getElementById("hidCurrdate");
    var hidQuotationDate = document.getElementById("hidQuotationDate");

    if (dtEscalateDate.GetText() == "") {
        strerrmsg += "Date \n";
    }

    if (trimAll(dtEscalateDate.GetText()) != "" && trimAll(hidCurrdate.value) != "")
        if (fnCompareDt(dtEscalateDate.GetText(), hidCurrdate.value) == 1)
            strerrmsg += "Closed Date should be less than or equal to Current Date\n";

    if (trimAll(dtEscalateDate.GetText()) != "" && trimAll(hidQuotationDate.value) != "")
        if (fnCompareDt(hidQuotationDate.value , dtEscalateDate.GetText()) == 1)
            strerrmsg += "Closed Date should be greater than or equal to Quotation Date\n";

    if (cboClosureStatus.GetText() == "") {
        strerrmsg += "Closure Status  \n";
    }

    if (cboClosedBy.GetText() == "") {
        strerrmsg += "Closed By \n";
    }


    if (strerrmsg !== "") {
        alert("Enter Valid Data for.\n" + strerrmsg);
        e.processOnServer = false;
    }
    else {
        gv_Completion.UpdateEdit();
    }
}


function ontextchangedStatus(s) {

    var hidClosureStatusID = document.getElementById("hidClosureStatusID");
    var hidClosureStatus = document.getElementById("hidClosureStatus");
    hidClosureStatusID.value = s.lastSuccessValue;
    hidClosureStatus.value = s.lastSuccessText;
}


function ontextchangedExecutive(s) {

    var hidExeExecutiveID = document.getElementById("hidExeExecutiveID");
    var hidExeExecutive = document.getElementById("hidExeExecutive");
    hidExeExecutiveID.value = s.lastSuccessValue;
    hidExeExecutive.value = s.lastSuccessText;
}