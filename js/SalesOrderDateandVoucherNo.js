var strerrmsg;
var transactionctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
var ctrlstr=transactionctrl +"_" + contentholder+"_";


  var usrctrlPartNumber;
  var txtItem;
  var chkDetail;
  var hidPartNumber;
  var hidItem;
  var hidItemID;
  var hidInchargeID;
  var hidIncharge;
  var hidCustomer;
  var usrctrlCust;
  
function fnElements()
{
     usrctrlPartNumber=document.getElementById(pageCtrlBaseStr+"usrctrlPartNumber_txtsearch");
     txtItem=document.getElementById(pageCtrlBaseStr+"txtItem");
     chkDetail=document.getElementById(pageCtrlBaseStr+"chkReportType");
     hidPartNumber=document.getElementById(pageCtrlBaseStr+"hidPartNumber");
     hidItem=document.getElementById(pageCtrlBaseStr+"hidItem");
     hidItemID=document.getElementById(pageCtrlBaseStr+"hidItemID");
     hidCustomer=document.getElementById(pageCtrlBaseStr+"hidCustomer");
     usrctrlCust=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
    
}
function fnPartNumberValidate()
{
    fnElements();
    txt_ParamPart=document.getElementById(pageCtrlBaseStr+"usrctrlPartNumber_webfnparam");
    if(trimAll(txt_ParamPart.value)=="")    
    if(trimAll(usrctrlPartNumber.value)=="")
    {
        hidPartNumber.value="";
        hidItem.value="";
        hidItemID.value="";
        txtItem.value="";
    }   
                
}
function fnCustomerValidate()
{
    fnElements();
    txtCustParm =document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_webfnparam");
    if(trimAll(txtCustParm.value)=="")
    if(trimAll(usrctrlCust.value)=="")
    {
        hidCustomer.value="";
    }   
                
}
 
function fnchkDetail()
{
     fnElements();
     if (chkDetail.checked == true)
     {
      usrctrlPartNumber.disabled=false
     }
     else
     {
      usrctrlPartNumber.value="";
      hidItem.value="";
      hidPartNumber.value ="";
      hidItemID.value="";
      txtItem.value="";
      usrctrlPartNumber.disabled=true;
     }
}
        
function fnItemselectedPartNumber()
{
    fnElements();
    var ItemPartNumber =new Array();
    var strSplitTxt=usrctrlPartNumber.value;
    ItemPartNumber=strSplitTxt.split(",");
    usrctrlPartNumber.value = ItemPartNumber[0];
    txtItem.value = ItemPartNumber[1];
    hidPartNumber.value = ItemPartNumber[0];
    hidItem.value =ItemPartNumber[1];
    hidItemID.value=usrctrlPartNumberid.value;
}

function fnCustSelected()
{
 fnElements();
 hidCustomer.value = usrctrlCust.value;
}

function fnvoucherDateandNo()
{
    strerrmsg=""
    var hid_CurrDt=document.getElementById(pageCtrlBaseStr+"hidCurrDt");
    var txt_Date=document.getElementById(pageCtrlBaseStr+"txtDateFrom");     
    var txt_DateTo=document.getElementById(pageCtrlBaseStr+"txtDateTo");     
    var txt_DueDate=document.getElementById(pageCtrlBaseStr+"txtDueDateFrom");     
    var txt_DueDateTo=document.getElementById(pageCtrlBaseStr+"txtDueDateTo");
    var usrctrlVoucherNoFrm = document.getElementById(pageCtrlBaseStr + "txtVoucherFrom");
    var usrctrlVoucherNoTo = document.getElementById(pageCtrlBaseStr + "txtVoucherTo");        
    if(trimAll(txt_Date.value)!="" && trimAll(txt_DateTo.value)!="") 
    {
       if(fnCompareDt(txt_Date.value,hid_CurrDt.value)==1)
          strerrmsg="Date From should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_DateTo.value,hid_CurrDt.value)==1)
               strerrmsg="Date To should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_Date.value,txt_DateTo.value)==1)
               strerrmsg="Date From should be less than Date To\n";
          
    }    
    if(trimAll(txt_DueDate.value)!="" && trimAll(txt_DueDateTo.value)!="") 
    {
       //if(fnCompareDt(txt_DueDate.value,hid_CurrDt.value)==1)
       //   strerrmsg="Due Date From should be Less than or equal to Current Date\n";
       //else if(fnCompareDt(txt_DueDateTo.value,hid_CurrDt.value)==1)
       //        strerrmsg="Due Date To should be Less than or equal to Current Date\n";
       if(fnCompareDt(txt_DueDate.value,txt_DueDateTo.value)==1)
               strerrmsg="Due Date From should be less than Due Date To\n";
          
    }
//   if(!/^[0-9]+$/.test(usrctrlVoucherNoFrm))
//   {
//     strerrmsg=("Please only enter numeric characters only")
 // }
   if(trimAll(usrctrlVoucherNoFrm.value)!="" && trimAll(usrctrlVoucherNoTo.value)!="") 
    {   
     if (parseInt(usrctrlVoucherNoFrm.value) > parseInt(usrctrlVoucherNoTo.value))
     strerrmsg=("Voucher No From Should be less than Voucher No To");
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



  



