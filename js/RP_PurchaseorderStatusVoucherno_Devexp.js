var strerrmsg;
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlBaseStr1=masterctrl +"_" + contentholder+"_"  ;
var VoucherNoFrm;
var VoucherNoTo;
var hid_CurrDt;
var txt_DueDate;
var txt_DueDateTo;
var hidvdtfrom;
function fnElements11()
{    
     hid_CurrDt=document.getElementById(pageCtrlBaseStr1+"hidCurrDt");
     VoucherNoFrm = document.getElementById(pageCtrlBaseStr1 + "txtPONoFrom");
     VoucherNoTo = document.getElementById(pageCtrlBaseStr1 + "txtPOTo");
     txt_DateTo=document.getElementById(pageCtrlBaseStr1+"txtDateTo"); 
     txt_Date=document.getElementById(pageCtrlBaseStr1+"txtDateFrom"); 
     txt_DueDate=document.getElementById(pageCtrlBaseStr1+"txtDueFrom");     
     txt_DueDateTo=document.getElementById(pageCtrlBaseStr1+"txtDueTo");
 }  
function fntxtVnoSelected()
{
    fnElements11();
     fnCustomizationWindowClear();
strerrmsg=""
if(trimAll(txt_Date.value)!="" ) 
{
if(fnCompareDt(txt_Date.value,hid_CurrDt.value)==1)
strerrmsg +="Date From should be Less than or equal to Current Date\n";

 
}
 if( trimAll(txt_DateTo.value)!="")
 {
   if(fnCompareDt(txt_DateTo.value,hid_CurrDt.value)==1)
strerrmsg +="Date To should be Less than or equal to Current Date\n";
 }
 if(trimAll(txt_Date.value)!="" &&  trimAll(txt_DateTo.value)!="")
 {
   if(fnCompareDt(txt_Date.value,txt_DateTo.value)==1)
strerrmsg +="Date From should be less than Date To\n";
 }

//if(trimAll(txt_DueDate.value)!="" ) 
//    {
//       if(fnCompareDt(txt_DueDate.value,hid_CurrDt.value)==1)
//          strerrmsg+="Due Date From should be Less than or equal to Current Date\n";
//    }
    
    //if( trimAll(txt_DueDateTo.value)!="")
    //{
    // if(fnCompareDt(txt_DueDateTo.value,hid_CurrDt.value)==1)
    //           strerrmsg+="Due Date To should be Less than or equal to Current Date\n";
    //}
    if(trimAll(txt_DueDate.value)!="" && trimAll(txt_DueDateTo.value)!="")
    {
      if(fnCompareDt(txt_DueDate.value,txt_DueDateTo.value)==1)
               strerrmsg+="Due Date From should be less than Due Date To\n";
    }
    
if(trimAll(VoucherNoFrm.value)!="" && trimAll(VoucherNoTo.value)!="") 
{
if (parseInt(VoucherNoFrm.value) > parseInt(VoucherNoTo.value))
     strerrmsg+=("Voucher No From Should be less than Voucher No To");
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
function fnGetIfFilters() 
       {  
       
      
       
                PnlDateFilter = document.getElementById(pageCtrlBaseStr+ "PnlDateFilter");  
                 chkIsFilter = document.getElementById(pageCtrlBaseStr+ "chkFilters");    
              
              
            if (chkIsFilter.checked==true)
               {
                  chkIsFilter.Checked = true;
                
                      PnlDateFilter.style.display="table-cell";
                    
                }
            else 
               {
                chkIsFilter.Checked = false;
                 PnlDateFilter.style.display="none";
                 
             
               }                       
                                            
          }  
         function fnCustomizationWindowbtnClick(s, e)
{

    if (PurchaseOrderStatus.IsCustomizationWindowVisible())//grid
        PurchaseOrderStatus.HideCustomizationWindow();

    else
        PurchaseOrderStatus.ShowCustomizationWindow();
    UpdateButtonText();
}

function UpdateButtonText()
       {
            var text = PurchaseOrderStatus.IsCustomizationWindowVisible() ? "Hide" : "Show";
            text += " Customization Window";
            POStatus.SetText(text);
        }


function fnCustomizationWindowClear(s, e) 
{


    PurchaseOrderStatus.HideCustomizationWindow();
    UpdateButtonText();
return true;

}
function PurchaseOrderStatus_CustomizationWindowCloseUp(s, e) 
{
    UpdateButtonText();
}
function fnexporttype()
{

var err="";
var cboEMode=document.getElementById(pageCtrlBaseStr1+"cboEMode").value;
var cboExport=document.getElementById(pageCtrlBaseStr1+"cboExport").value;
if ((cboEMode ==0) && (cboExport ==-1))
{
err="Select Export Mode And Export Type \n";
}
else if (cboEMode == 0)
{
err="Select Export Mode \n";
}
else if (cboExport == -1)
{
err="Select Export Type \n";
}
 if(err!="")
      {
        alert(err)
        return false
          }
        return true
          }    
          
//  function fnchange()
//  {
//  
//   fnElements11()
//   
//  }