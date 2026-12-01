
var dtDate;
var txtStatus;
var dtFollowUpDate;
var txtContactedPerson;
var dtOrderExpectedDate;
var cboCustomerStatus;
var txtContactedPhone;
var txtFeedbackRemarks;
var hidQuotationDate;

function fnGridAddValidate(s, e) {
    var strerrmsg = "";

    gv_FeedBack.AddNewRow();
}



function fnGridUpdateValidate(s, e) {
    
    var strerrmsg = "";
    var hidCurrdate = document.getElementById("hidCurrdate");
    hidQuotationDate = document.getElementById("hidQuotationDate");

    if (dtDate.GetText() == "") {
        strerrmsg += "Date \n";
    }

    if (trimAll(dtDate.GetText()) != "" && trimAll(hidCurrdate.value) != "")
        if (fnCompareDt(dtDate.GetText(), hidCurrdate.value) == 1)
            strerrmsg += "Date should be less than or equal to Current Date\n";

    if (trimAll(dtDate.GetText()) != "" && trimAll(hidQuotationDate.value) != "")
        if (fnCompareDt(hidQuotationDate.value, dtDate.GetText()) == 1)
            strerrmsg += "Date should be greater than Quotation date\n";

    if (cboFollowupStatus.GetText() == "") {
        strerrmsg += "Followup Status \n";
    }

    if (trimAll(dtFollowUpDate.GetText()) == "") {
        strerrmsg += "Next Followup On \n";
    }

    //if (trimAll(dtFollowUpDate.GetText()) != "" && trimAll(hidCurrdate.value) != "")
    //    if (fnCompareDt(dtFollowUpDate.GetText(), hidCurrdate.value) == 0)
    //        strerrmsg += "Next Followup On should be greater than Current Date\n";

    //if (trimAll(dtFollowUpDate.GetText()) != "" && trimAll(hidCurrdate.value) != "")
    //    if (fnCompareDt(dtFollowUpDate.GetText(), hidCurrdate.value) == 2)
    //        strerrmsg += "Next Followup On should be greater than Current Date\n";

    if (trimAll(dtFollowUpDate.GetText()) != "" && trimAll(dtDate.GetText()) != "")
        if (fnCompareDt(dtFollowUpDate.GetText(), dtDate.GetText()) == 2)
            strerrmsg += "Next Followup On should be greater than Current Follow-up Date\n";

    if (trimAll(dtFollowUpDate.GetText()) != "" && trimAll(hidQuotationDate.value) != "")
        if (fnCompareDt(dtFollowUpDate.GetText(), hidQuotationDate.value) == 2)
            strerrmsg += "Next Followup On should be greater than Quotation Date\n";

    //    if (trimAll(cboContactedPerson.GetText()) == "") 
    //        {
    //            strerrmsg += "Contacted Person" + "\n";
    //        }
    //        if (trimAll(txtContactedPhone.GetText()) == "") {
    //            strerrmsg += "Contacted Phone" + "\n";
    //        }

   
    if (trimAll(cboContactedPerson.GetText()) == "" && trimAll(txtContactedPhone.GetText()) == "" && trimAll(txtFeedbackRemarks.GetText()) == "")
        strerrmsg += "Feedback Remarks\n";

    if (cboCustomerStatus.GetText() == "") {
        strerrmsg += "Customer Status\n";
    }

    if (trimAll(dtOrderExpectedDate.GetText()) == "") {
        strerrmsg += "Order Expected Date\n";
    }
 
    //if (trimAll(dtOrderExpectedDate.GetText()) != "" && trimAll(hidQuotationDate.value) != "")
    //    if (fnCompareDt(hidQuotationDate.value, dtOrderExpectedDate.GetText()) == 1)
    //        strerrmsg += "Order Expected Date should be greater than Quotation date\n";

    //if (trimAll(dtOrderExpectedDate.GetText()) != "" && trimAll(hidCurrdate.value) != "")
    //    if (fnCompareDt(dtOrderExpectedDate.GetText(), hidCurrdate.value) == 2)
    //        strerrmsg += "Order Expected Date should be greater than Current Date\n";

    //if (trimAll(dtOrderExpectedDate.GetText()) != "" && trimAll(hidCurrdate.value) != "")
    //    if (fnCompareDt(dtOrderExpectedDate.GetText(), hidCurrdate.value) == 2)
    //        strerrmsg += "Order Expected Date should be greater than Current Date\n";

    if (trimAll(dtOrderExpectedDate.GetText()) != "" && trimAll(hidQuotationDate.value) != "")
        if (fnCompareDt(dtOrderExpectedDate.GetText(), hidQuotationDate.value) == 2)
            strerrmsg += "Order Expected Date should be greater than Quotation Date\n";
    
    if (strerrmsg !== "") {
        alert("Enter Valid Data for.\n" + strerrmsg);
        e.processOnServer = false;
    }
    else {
        gv_FeedBack.UpdateEdit();
    }
}


function ontextchangedStatus(s) {
    

    var hidFollowupStatusID = document.getElementById("hidFollowupStatusID");
    var hidStatus = document.getElementById("hidStatus");
    hidFollowupStatusID.value = s.lastSuccessValue;
    hidStatus.value = s.lastSuccessText;
}


function ontextchangedCustomerStatus(s) {
    
    var hidCustomerStatusID = document.getElementById("hidCustomerStatusID");
    var hidCustomerStatus = document.getElementById("hidCustomerStatus");
    hidCustomerStatusID.value = s.lastSuccessValue;
    hidCustomerStatus.value = s.lastSuccessText;
}

function ontextchangedContact(s) {
    
    var arRes = new Array();
    var hidContactedPersonID = document.getElementById("hidContactedPersonID");
    var hidContactedPerson = document.getElementById("hidContactedPerson");
    var hidContactPersonChange = document.getElementById("hidContactPersonChange");
    arRes = s.lastSuccessText.split("-");
    if (arRes.length > 1) {
        txtContactedPhone.SetText(arRes[1]);
    }
    hidContactedPersonID.value = s.lastSuccessValue;
    hidContactedPerson.value = s.lastSuccessText;
}

