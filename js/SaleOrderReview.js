

function fnGridAddValidate(s, e) {
    var strerrmsg = "";
       gv_Review.AddNewRow();
}

function fnGridUpdateValidate(s, e) {

    var strerrmsg = "";
    var hidCurrdate = document.getElementById("hidCurrdate");

    if (dtEscalateDate.GetText() == "") {
        strerrmsg += "Next Review On \n";
    }
    
    if (trimAll(dtEscalateDate.GetText()) != "" && trimAll(hidCurrdate.value) != "") {
        var EDate;
        var CurrentDate;
        Edate = new Date(dtEscalateDate.GetText());
        CurrentDate= new Date(hidCurrdate.value);

        if (Edate < CurrentDate)
            strerrmsg += "Next Review On should be greater than or equal to Current Date\n";
    }

    
    if (chkEscalate.GetChecked() == true) {
        if (CIcboEscalatedTo.GetText() == "") {
            strerrmsg += "Escalated To \n";
        }

        if (CIcboEscalateReason.GetText() == "") {
            strerrmsg += "Escalate Reason \n";
        }
    }

    if (strerrmsg !== "") {
        alert("Enter Valid Data for.\n" + strerrmsg);
        e.processOnServer = false;
    }
    else {
       
        gv_Review.UpdateEdit();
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


function onCheckboxEscalatechanged(s) {
    var chkvalue = s.GetChecked();

    if (chkvalue == true) {

        CIlblExecutive.SetVisible(true);
        CIcboEscalatedTo.SetVisible(true);
        CILblEscalateReason.SetVisible(true);
        CIcboEscalateReason.SetVisible(true);
    }
    else {

        CIlblExecutive.SetVisible(false);
        CIcboEscalatedTo.SetVisible(false);
        CILblEscalateReason.SetVisible(false);
        CIcboEscalateReason.SetVisible(false);
        CIcboEscalatedTo.SetValue(null);
        CIcboEscalateReason.SetValue(null); 
        
    }

}