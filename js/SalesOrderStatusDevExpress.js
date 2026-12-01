var strerrmsg;
var transactionctrl="IdeatecMaster";
var contentholder="ContentPlaceHolder1";
var pageCtrlBaseStr=transactionctrl +"_" + contentholder+"_"  ;
var ctrlstr=transactionctrl +"_" + contentholder+"_";



function fnCustomizationWindowbtnClick(s, e)
{

    if (sbSalesOrder.IsCustomizationWindowVisible())
        sbSalesOrder.HideCustomizationWindow();

    else
        sbSalesOrder.ShowCustomizationWindow();
    UpdateButtonText();
}

function UpdateButtonText()
       {
            var text = sbSalesOrder.IsCustomizationWindowVisible() ? "Hide" : "Show";
            text += " Customization Window";
            SalesOrderRegister.SetText(text);
        }


function fnCustomizationWindowClear(s, e) 
             {
          sbSalesOrder.HideCustomizationWindow();
          UpdateButtonText();
       return true;
          
              }

function sbSalesOrder_CustomizationWindowCloseUp(s, e) 
       {
        UpdateButtonText();
       }
function fnCustomerSelected()
        {
          var usrctrlCustomer;
          var hidCustomer;
          usrctrlCustomer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
          hidCustomer=document.getElementById(pageCtrlBaseStr+"hidCustomer");
          hidCustomer.value=usrctrlCustomer.value;
         }       
        
     
  function fnGetIfFilters() 
       {  
      
              var chkIsFilter = document.getElementById(pageCtrlBaseStr+"chkFilters");
              var PnlDateFilter = document.getElementById(pageCtrlBaseStr+"PnlDateFilter");
              
              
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
          
          
          function fnExport()
        {
        cboExport= document.getElementById(pageCtrlBaseStr+ "cboExport"); 
    if (cboExport.value == -1)
       {
     alert("Select Export Type");
     return false;
        }
     return true;
      }
      
      
      
      function fnFromToDateCompare()
{ 


    strerrmsg=""
       fnCustomizationWindowClear();
    var hid_CurrDt=document.getElementById(ctrlstr+"hidCurrDt");
    var txt_Date=document.getElementById(ctrlstr+"txtDateFrom");
    var txt_DateTo=document.getElementById(ctrlstr+"txtDateTo");
    var usrctrlVoucherNoFrm=document.getElementById(ctrlstr+"txtSONoFrom");
    var usrctrlVoucherNoTo=document.getElementById(ctrlstr+"txtSOTo");
    var txt_DueDate=document.getElementById(ctrlstr+"txtDueFrom");     
    var txt_DueDateTo=document.getElementById(ctrlstr+"txtDueTo");
    //if(trimAll(txt_Date.value)!="" && trimAll(txt_DateTo.value)!="") 
    //if(trimAll(txt_Date.value)!="" ) 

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

  //if(trimAll(txt_DueDate .value)!="" && trimAll(txt_DueDateTo.value)!="") 
  // if(trimAll(txt_DueDate.value)!="" ) 
  //  {
  //     if(fnCompareDt(txt_DueDate.value,hid_CurrDt.value)==1)
  //        strerrmsg+="Due Date From should be Less than or equal to Current Date\n";

  //  }
    
  //  if( trimAll(txt_DueDateTo.value)!="")
  //  {
  //   if(fnCompareDt(txt_DueDateTo.value,hid_CurrDt.value)==1)
  //             strerrmsg+="Due Date To should be Less than or equal to Current Date\n";
  //  }
    if(trimAll(txt_DueDate.value)!="" && trimAll(txt_DueDateTo.value)!="")
    {
      if(fnCompareDt(txt_DueDate.value,txt_DueDateTo.value)==1)
               strerrmsg+="Due Date From should be less than Due Date To\n";
            }


    if(trimAll(usrctrlVoucherNoFrm.value)!="" && trimAll(usrctrlVoucherNoTo.value)!="") 
    {   
     if (parseInt(usrctrlVoucherNoFrm.value) > parseInt(usrctrlVoucherNoTo.value))
    strerrmsg +=("SO No From Should be less than  SO No To");
    }   

    if(strerrmsg!="")
    {
        alert(strerrmsg);
        return false;
    }
    
    return true;
      }


      function OnMoreInfoClick(contentUrl) {
          CNPopUpCtrl.SetContentUrl(contentUrl);
          CNPopUpCtrl.Show();
      }
      function fnHidepopupEscalate() {
          CNPopUpCtrl.Hide();
          sbSalesOrder.PerformCallback();
      }

