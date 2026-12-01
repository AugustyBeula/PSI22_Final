var dtEscalateDate;
var cboEscalateReason;
var cboEscalateReason;

function fnGridAddValidate(s, e) {
    var strerrmsg = "";

    gv_Escalate.AddNewRow();
}



function fnGridUpdateValidate(s, e) {
    
    var strerrmsg = "";
    var hidCurrdate = document.getElementById("hidCurrdate");
 
    if (dtEscalateDate.GetText() == "") {
        strerrmsg += "Date \n";
    }
    
    if(trimAll(dtEscalateDate.GetText())!="" && trimAll(hidCurrdate.value)!="" ) 
                if(fnCompareDt(dtEscalateDate.GetText(),hidCurrdate.value)==1)
                    strerrmsg+="Escalate Date should be less than or equal to Current Date\n";
                    
    if (cboEscalatedTo.GetText() == "") {
        strerrmsg += "Escalated To \n";
    }

    if (cboEscalateReason.GetText() == "") {
        strerrmsg += "Escalate Reason \n";
    }

    
    if (strerrmsg !== "") {
        alert("Enter Valid Data for.\n" + strerrmsg);
        e.processOnServer = false;
    }
    else {
        gv_Escalate.UpdateEdit();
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