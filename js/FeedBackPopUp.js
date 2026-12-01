var dtDate;
var txtStatus;
var dtFollowUpDate;
var txtContactedPerson;
var dtFollowUpDate;
var txtContactedPhone;
var txtRemarks;

function fnGridAddValidate(s, e) {
    var strerrmsg = "";

      gv_FeedBack.AddNewRow();
      }



function fnGridUpdateValidate(s, e)
 {
    var strerrmsg = "";
     var hidCurrdate = document.getElementById("hidCurrdate");
     
    if (dtDate.GetText() == "")
    {
        strerrmsg += "Date \n";
    }
    
    if(trimAll(dtDate.GetText())!="" && trimAll(hidCurrdate.value)!="" ) 
                if(fnCompareDt(dtDate.GetText(),hidCurrdate.value)==1)
                    strerrmsg+="Feedback Date should be less than or equal to Current Date\n";
        
                    
    if (cboStatus.GetText() == "") 
    {
        strerrmsg += "Status \n";
    }

    if (trimAll(dtFollowUpDate.GetText()) == "")
     {
        strerrmsg += "Next Followup On\n";
    }
    
    if(trimAll(dtFollowUpDate.GetText())!="" && trimAll(hidCurrdate.value)!="" ) 
                if(fnCompareDt(dtFollowUpDate.GetText(),hidCurrdate.value)==0)
                    strerrmsg+="Next Followup On should be greater than Current Date\n";
    
    if(trimAll(dtFollowUpDate.GetText())!="" && trimAll(hidCurrdate.value)!="" ) 
                if(fnCompareDt(dtFollowUpDate.GetText(),hidCurrdate.value)==2)
                    strerrmsg+="Next Followup On should be greater than Current Date\n";

//    if (trimAll(cboContactedPerson.GetText()) == "") 
//        {
//            strerrmsg += "Contacted Person" + "\n";
//        }
//        if (trimAll(txtContactedPhone.GetText()) == "") {
//            strerrmsg += "Contacted Phone" + "\n";
//        }

if (trimAll(cboContactedPerson.GetText()) == "" && trimAll(txtContactedPhone.GetText()) == "" && trimAll(txtRemarks.GetText()) == "") 
    strerrmsg+="Remarks\n";
    
    if (strerrmsg !== "") 
         {
        alert("Enter Valid Data for.\n" + strerrmsg);
        e.processOnServer = false;
         }
         else
     {
        gv_FeedBack.UpdateEdit();
    }
}


function ontextchangedStatus(s) {
    
    var hidCollectionStatusID = document.getElementById("hidCollectionStatusID");
    var hidStatus = document.getElementById("hidStatus");
    hidCollectionStatusID.value = s.lastSuccessValue;
    hidStatus.value = s.lastSuccessText;
}


function ontextchangedContact(s) {
    var arRes = new Array();         
    var hidContactedPersonID = document.getElementById("hidContactedPersonID");
    var hidContactedPerson = document.getElementById("hidContactedPerson");
    var hidContactPersonChange = document.getElementById("hidContactPersonChange");
    arRes = s.lastSuccessText.split("-");
    if(arRes.length > 1)
    {
    txtContactedPhone.SetText(arRes[1]);
    }
    hidContactedPersonID.value = s.lastSuccessValue;
    hidContactedPerson.value = s.lastSuccessText;
    }

