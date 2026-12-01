// JScript File
    var strService="Reconciledservice";
    var masterctrl="IdeatecTransaction";
    var masterctrlsec="IdeatecMaster";
    var contentholder="ContentPlaceHolder1";
    var ctrlBasestr=masterctrl +"_" + contentholder+"_";

    
    var ddBankbook;
    var ddStatus;
    var txtreqdt;
    var hidCurrDt;
    var scount;
    var hidGUID;
    
      
function fnservice()
    {
      return strService;
    }
    

function RequestHandlerload()
    {

    }
function fnGeneral()
    {

    }
    
function fnFormatGrid()
    {

    }

function fnpageload()
    {
    }

function valueChange(s,e)
{
//alert(result);
postBackHiddenField(ctrlBasestr+"hid_Reconciled"); 
}

    function OnGetRowValues(values)
    {
       // alert('Ticket# ' + values[1]);
//        clientParkingTicketID.SetValue(values[0]);
      //gvwReceivedChequeClearingStatus1.SetEditValue.getName("EffectiveDate").SetValue('12-Jan-2011');
//        clientFineAmount.SetValue(values[2]);
//        clientPaymentAmount.SetValue(values[2]);

if (values != null)
{
        var focus = gvwReceivedChequeClearingStatus1.GetFocusedRowIndex();
        var column = 1;
        gvwReceivedChequeClearingStatus1.columns[10].name='10-Jan-2011';
        }

    }
    
function fnElements() 
{
       ddBankbook = document.getElementById(ctrlBasestr+"ddBankbook");
       ddStatus = document.getElementById(ctrlBasestr+"ddStatus"); 
       txtreqdt = document.getElementById(ctrlBasestr+"txtreqdt"); 
       hidCurrDt=document.getElementById(ctrlBasestr+"hidCurrDt");
       hidSelectCount = document.getElementById(ctrlBasestr + "hidSelectCount");
       hidGUID = document.getElementById(ctrlBasestr + "hidGID");
}

function fnvalidate() {
fnElements();
   var strerrmsg="";
   var strErrdt;
  
//    if(trimAll(ddBankbook .value)=="") 
//    strerrmsg+="Bank Book\n";

    if(trimAll(hidCurrDt.value)!="" && trimAll(txtreqdt.value)!="" ) 
        if(fnCompareDt(txtreqdt.value,hidCurrDt.value)==1)
            strerrmsg+="Date should be Less than or Equal to Current Date\n";
        else
            {
                var strErrdt=fnChkFinDate(txtreqdt.value,"Voucher");
                if(strErrdt!="1")
                strerrmsg +=strErrdt;
            }
            
     //scount=gvwReceivedChequeClearingStatus1.GetSelectedRowCount();
  
//    else if (scount >1)
//    {
//        alert("PriceList Name should not exceed 5");
//        return false;
//    }

//EffDate=gvwReceivedChequeClearingStatus1.GetSelectedRowCount();
//    if(trimAll(hidCurrDt.value)!="" && trimAll(EffDate.value)!="" ) 
//        if(fnCompareDt(EffDate.value,hidCurrDt.value)==1)
//            strerrmsg+="Effective Date should be Less than or Equal to Current Date\n";
//        else
//            {
//                var strErrdt=fnChkFinDate(EffDate.value,"Voucher");
//                if(strErrdt!="1")
//                strerrmsg +=strErrdt;
//            }
//            
//                        
//         if(trimAll(txtreqdt.value)!="")
//        {
//            if(fnCompareDt(txtreqdt.value,hidCurrDt.value)==1)
//            {
//                strErrMsg += "To Date should be Less than or equal to Current Date\n";
//            }       
//        }
    
    if(strerrmsg !="")
    {
        alert("Enter valid Data For.\n" +strerrmsg);
        return false;
     }
     else
       return true;        
}
    
function CallWebMethod(methodType)
{
    
    lblMsg=document.getElementById("lblmsg");
    lblMsg.innerText ="";
    
    fnElements();
    var strparam="";

    switch(methodType)
    {
        case "update":
                    ModeFlag=true;
                    return strparam + "^" + hidCurrDt.value + "^" + hidGUID.value;
                    break;
       case "clear":
                     ModeFlag=true;  
                     return strparam + "^" + hidGUID.value;
                     break;          
    }
}

function fnUpdate(result) {
    lblMsg=document.getElementById("lblmsg");
    var divamod=document.getElementById("divmod");
    var lblAlertMsg=document.getElementById("lblAlertMsg");
    if(lblAlertMsg!=null)
    lblAlertMsg.innerHTML="";
    if(result== -1  ||  result==-100)
    {
        divamod.style.display="table-cell";
        fnDisErr("Reconcile", result, "Updation", "Updated",lblMsg  );
//        fnusrctrl_moddelBlock();
    }
    else
    {
    if(result=="1")
    {
        fnDisErr("Reconcile", result, "Updation", "Updated",lblMsg  );
        //fnctrlSetting();
        fnclear();
    }
    else
    {
        divamod.style.display = "table-cell";
        if (result == "0") {
            var str = "Fill the grid then only updation will work";
            lblMsg.innerText = str;
            //        fnclear();
        }
    }
}
if (result == "2") {
    alert("Atleast one Row should be Reconciled");
    return false;
}
}

function fnclear() {
    if(ModeFlag==false)
    {
        fnElements();
        
        ddBankbook.value="-1";
        ddStatus.value="0";
        
        document.getElementById(ctrlBasestr + "AMDVC_" +"ctrlmode").value="0";
        var divamod=document.getElementById("divmod");
        divamod.style.display="table-cell";
        
        ddBankbook.disabled=false;
        ddStatus.disabled=false;
        txtreqdt.value=hidCurrDt.value;
//        hidSelectCount.value="0";
       postBackHiddenField(ctrlBasestr+"hid_Clear");
    }
    if  (ModeFlag==true)
    {
        ddBankbook.disabled=true;
        ddStatus.disabled=true;
        postBackHiddenField(ctrlBasestr+"hid_Grid");   

    }
}
    
function fnCtrlvisible()
{
    var divaadd=document.getElementById("divadd");
    var divamod=document.getElementById("divmod");        
    var divadel=document.getElementById("divdel");    
    var divaSearch=document.getElementById("divSearch");     
    var divaReport=document.getElementById("divReport");
    
    divadd.style.display ="none";
    divamod.style.display="table-cell";
    divadel.style.display="none";
    divaSearch.style.display="none";
    divaReport.style.display="none";
}  



    function fnValidateRec()
    {
        fnElements();
        var strerrmsg="";
        if(ddBankbook.value=="-1")
            strerrmsg+=" Bank Book \n"
            
        if(strerrmsg !="")
        {
            alert("Enter valid Data For.\n" +strerrmsg);
            return false;
         }
         else
           return true;  
    }
    
//  function fndatevalidate()
//    {
//


    function fnChkBounce(chkBounce) {


        r = confirm("Do you want to set Cheque Bounce?")
        if (r == true) {
            postBackHiddenField(ctrlBasestr + "hidChkBounce");
        }
        else {
            chkBounce.checked = false;
            return false;
        }
    }