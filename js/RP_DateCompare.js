// JScript File
var strerrmsg;
var transactionctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=transactionctrl +"_" + contentholder+"_";
function fnPORegDateCompare()
{
    strerrmsg=""
    var hid_CurrDt=document.getElementById(ctrlstr+"hidCurrDt");
    var txt_Date=document.getElementById(ctrlstr+"txtDate");     
    var txt_DateTo=document.getElementById(ctrlstr+"txtDateTo");     
    var txt_DueDate=document.getElementById(ctrlstr+"txtDueDate");     
    var txt_DueDateTo=document.getElementById(ctrlstr+"txtDueDateTo");
    //var reptype=document.getElementById(ctrlstr+"chkReportType");         
    if(trimAll(txt_Date.value)!="" && trimAll(txt_DateTo.value)!="") 
    {
       //if(fnCompareDt(txt_Date.value,hid_CurrDt.value)==1)
       //   strerrmsg="Date From should be Less than or equal to Current Date\n";
       //else if(fnCompareDt(txt_DateTo.value,hid_CurrDt.value)==1)
       //        strerrmsg="Date To should be Less than or equal to Current Date\n";
        //else if(fnCompareDt(txt_Date.value,txt_DateTo.value)==1)
        if (fnCompareDt(txt_Date.value, txt_DateTo.value) == 1)
               strerrmsg="Date From should be less than Date To\n";
          
    }    
    if(trimAll(txt_DueDate.value)!="" && trimAll(txt_DueDateTo.value)!="") 
    {
       //if(fnCompareDt(txt_DueDate.value,hid_CurrDt.value)==1)
       //   strerrmsg="Due Date From should be Less than or equal to Current Date\n";
       //else if(fnCompareDt(txt_DueDateTo.value,hid_CurrDt.value)==1)
       //        strerrmsg="Due Date To should be Less than or equal to Current Date\n";
        //else if(fnCompareDt(txt_DueDate.value,txt_DueDateTo.value)==1)
        if (fnCompareDt(txt_DueDate.value, txt_DueDateTo.value) == 1)
               strerrmsg="Due Date From should be less than Due Date To\n";
          
    }
    if (trimAll(txt_Date.value) != "") {
        if (fnCompareDt(txt_Date.value, hid_CurrDt.value) == 1)
            strerrmsg = "Date From should be Less than or equal to Current Date\n";
    }
    if (trimAll(txt_DateTo.value) != "") {
        if (fnCompareDt(txt_DateTo.value, hid_CurrDt.value) == 1)
            strerrmsg = "Date To should be Less than or equal to Current Date\n";
    }
    if(strerrmsg!="")
    {
        alert(strerrmsg);
        return false;
    }
    
    return true;
}
function fnFromToDateCompare()
{
    strerrmsg=""
    var hid_CurrDt=document.getElementById(ctrlstr+"hidCurrDt");
    var txt_Date=document.getElementById(ctrlstr+"txtDateFrom");
    var txt_DateTo=document.getElementById(ctrlstr+"txtDateTo");
    if(trimAll(txt_Date.value)!="" && trimAll(txt_DateTo.value)!="") 
    {
       if(fnCompareDt(txt_Date.value,hid_CurrDt.value)==1)
          strerrmsg="Date From should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_DateTo.value,hid_CurrDt.value)==1)
               strerrmsg="Date To should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_Date.value,txt_DateTo.value)==1)
               strerrmsg="Date From should be Less than Date To\n";
          
    }    
    if(strerrmsg!="")
    {
        alert(strerrmsg);
        return false;
    }
    
    return true;
}

function fnDueDateCompare()
{
    strerrmsg=""
    var hid_CurrDt=document.getElementById(ctrlstr+"hidCurrDt");
    var txt_DueDateFrom=document.getElementById(ctrlstr+"txtDueDateFrom");     
    var txt_DueDateTo=document.getElementById(ctrlstr+"txtDueDateTo");     
    
    if(trimAll(txt_DueDateFrom.value)!="" && trimAll(txt_DueDateTo.value)!="") 
    {
//       if(fnCompareDt(txt_DueDateFrom.value,hid_CurrDt.value)==1)
//          strerrmsg="Date From should be Less than or equal to Current Date\n";
//       else if(fnCompareDt(txt_DueDateTo.value,hid_CurrDt.value)==1)
//               strerrmsg="Due Date To should be Less than or equal to Current Date\n";
        if(fnCompareDt(txt_DueDateFrom.value,txt_DateTo.value)==1)
               strerrmsg="Due Date From should be Greater than Due Date To\n";
          
    }    
    if(strerrmsg!="")
    {
        alert(strerrmsg);
        return false;
    }
    
    return true;
}

function fnFromToDateCompareValidate()
{
    strerrmsg=""
    var hid_CurrDt=document.getElementById(ctrlstr+"hidCurrDt");
    var txt_Date=document.getElementById(ctrlstr+"txtDateFrom");
    var txt_DateTo=document.getElementById(ctrlstr+"txtDateTo");
    if (trimAll(txt_Date.value)=="")
        strerrmsg+="Date From\n";
    if (trimAll(txt_DateTo.value)=="")
        strerrmsg+="Date To\n";
                      
    if(trimAll(txt_Date.value)!="" && trimAll(txt_DateTo.value)!="") 
    {
       if(fnCompareDt(txt_Date.value,hid_CurrDt.value)==1)
          strerrmsg="Date From should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_DateTo.value,hid_CurrDt.value)==1)
               strerrmsg="Date To should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_Date.value,txt_DateTo.value)==1)
               strerrmsg="Date From should be Less than Date To\n";
          
    }    
    if(strerrmsg!="")
    {
        alert(strerrmsg);
        return false;
    }
    
    return true;
}
function fnTransValidate()
{
    if(fnRestrictSplChars()==false)
    return false;
    strerrmsg=""
    var hid_CurrDt=document.getElementById(ctrlstr+"hidCurrDt");
    var txt_Date=document.getElementById(ctrlstr+"txtDateFrom");
    var txt_DateTo=document.getElementById(ctrlstr+"txtDateTo");
    var txtVoucherFrom=document.getElementById(ctrlstr+"txtVoucherFrom");
    var txtVoucherTo=document.getElementById(ctrlstr+"txtVoucherTo");
    if (trimAll(txt_Date.value)=="")
        strerrmsg+="Date From\n";
    if (trimAll(txt_DateTo.value)=="")
        strerrmsg+="Date To\n";
                      
    if(trimAll(txt_Date.value)!="" && trimAll(txt_DateTo.value)!="") 
    {
       if(fnCompareDt(txt_Date.value,hid_CurrDt.value)==1)
          strerrmsg="Date From should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_DateTo.value,hid_CurrDt.value)==1)
               strerrmsg="Date To should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_Date.value,txt_DateTo.value)==1)
               strerrmsg="Date From should be Less than Date To\n";
          
    } 
    if(trimAll(txtVoucherFrom.value)!="" && trimAll(txtVoucherTo.value)!="") 
    {
         var VFrom =new Array();
         var VTo = new Array();
         var VocFrom = txtVoucherFrom.value;
         var VocTo = txtVoucherTo.value;
         var VFYear;
         var VTYear;
         VFrom = VocFrom.split("/");
         VTo = VocTo.split("/");
         VFYear = VFrom[1];
         VTYear = VTo[1];
         if(VFYear != VTYear)
            strerrmsg="V.No From Year and V.No To Year Should be Same \n";
         
    
    }
       
    if(strerrmsg!="")
    {
        alert(strerrmsg);
        
        return false;
    }
    else
    {    
        return true;
    }  
} 



function fnSoSFromToDateCompare()
{
    strerrmsg=""
    var hid_CurrDt=document.getElementById(ctrlstr+"hidCurrDt");
    var txt_Date=document.getElementById(ctrlstr+"txtDateFrom");     
    var txt_DateTo=document.getElementById(ctrlstr+"txtDateTo");     
    var txtDueFrom=document.getElementById(ctrlstr+"txtDueFrom");     
    var txtDueTo=document.getElementById(ctrlstr+"txtDueTo");     
    
    if(trimAll(txt_Date.value)!="" && trimAll(txt_DateTo.value)!="") 
    {
       if(fnCompareDt(txt_Date.value,hid_CurrDt.value)==1)
          strerrmsg +="Date From should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_DateTo.value,hid_CurrDt.value)==1)
               strerrmsg="Date To should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_Date.value,txt_DateTo.value)==1)
               strerrmsg+="Date From should be Less than Date To\n";
          
    }  
     if(trimAll(txtDueFrom.value)!="" && trimAll(txtDueTo.value)!="") 
    {
//       if(fnCompareDt(txtDueFrom.value,hid_CurrDt.value)==1)
//          strerrmsg+="Due Date From should be Less than or equal to Current Date\n";
//       else if(fnCompareDt(txt_DateTo.value,hid_CurrDt.value)==1)
//               strerrmsg="Date To should be Less than or equal to Current Date\n";
        if(fnCompareDt(txtDueFrom.value,txtDueTo.value)==1)
               strerrmsg+="Due Date From should be Less than Date To\n";
          
    }      
    if(strerrmsg!="")
    {
        alert(strerrmsg);
        return false;
    }
    else
    
    return true;
}
