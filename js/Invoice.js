
  var strService="InvoiceService";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
   

  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;

 
  var txtVNO;
  var txtDate;
  var txtCustomer
  var txtReference;
  var txtRemarks;
  var hidpb;
  var hidbranch;
  var hidpyear;
  var hidcustomerid;
  var gv_ID;
  var txt_Amount;
  var cboOthercharge;
  var cboInvoiceType;
  var ChkIsVat;
  var cboStockPoint;
  var cboBillAgainst;
  var cboTax;
   var gvtax;  
  var btnOtherGridAdd;
  var btnOtherGridUpdate;
  var btnOtherGridReset;
  var hidBAChange;
  var strmessage;
  var hidqtyoverride;
  var divstkpnt;
  var hidservicetaxyesno;
  var hidservicetaxpercent;
  var gvLabour;
  var gvtotal;
  var btnnewitem;
  var btnDcPurchase;
  var btnnew;
  var cboSalesExecutive;
  var gvlabourentry;
  var bolformreset=false;
  var lobourgrid;
 
  
    function fnservice()
           {    
                return strService;
           }
            function fnElements()
                {    
                     divstkpnt=document.getElementById(pageCtrlBaseStr+"divstkpnt");
                      hidBAChange=document.getElementById(pageCtrlBaseStr+"hidBAChange");  
                      cboInvoiceType=document.getElementById(pageCtrlBaseStr+"cboInvoiceType");
                      ChkIsVat=document.getElementById(pageCtrlBaseStr+"ChkIsVat");
                      cboStockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
                      cboBillAgainst=document.getElementById(pageCtrlBaseStr+"cboBillAgainst");
                      cboTax=document.getElementById(pageCtrlBaseStr+"cboTax");
                      hid_Date=document.getElementById(pageCtrlBaseStr+"hidDate");
                      gvtax=document.getElementById(pageCtrlBaseStr+"gvtax");
                       txtVNO=document.getElementById(pageCtrlBaseStr+"txtVNO");
                       txtDate=document.getElementById(pageCtrlBaseStr+"txtDate");
                       txtCustomer=document.getElementById(pageCtrlBaseStr+"txtCustomer");
                       txtReference=document.getElementById(pageCtrlBaseStr+"txtReference");                                              
                       txtRemarks=document.getElementById(pageCtrlBaseStr+"txtRemarks");
                       hidpb=document.getElementById(pageCtrlBaseStr+"hidpb");
                       hidbranch=document.getElementById(pageCtrlBaseStr+"hidbranch");
                       hidpyear=document.getElementById(pageCtrlBaseStr+"hidpyear");
                       hidcustomerid=document.getElementById(pageCtrlBaseStr+"hidcustomerid");
                       gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                       
                       gvlabourentry =document.getElementById(pageCtrlStrLabour+"GV_IdeaGrid");
                       
                       txt_Amount=document.getElementById(pageCtrlBaseStr+"txtAmount");
                       cboOthercharge=document.getElementById(pageCtrlBaseStr+"cboOthercharges");
                        hidqtyoverride=document.getElementById(pageCtrlBaseStr+"hidqtyoverride");
                       hidservicetaxyesno=document.getElementById(pageCtrlBaseStr+"hidservicetaxyesno");
                       hidservicetaxpercent=document.getElementById(pageCtrlBaseStr+"hidservicetaxpercent");
                       
                        gvLabour=document.getElementById(pageCtrlBaseStr+"gvLabour");
                        gvtotal=document.getElementById(pageCtrlBaseStr+"gvtotal");
                                                               
                    btnOtherGridAdd=document.getElementById(pageCtrlBaseStr+"btnOtherGridAdd");
                    btnOtherGridUpdate=document.getElementById(pageCtrlBaseStr+"btnOtherGridUpdate");
                    btnOtherGridReset=document.getElementById(pageCtrlBaseStr+"btnOtherGridReset");
                    btnDcPurchase=document.getElementById(pageCtrlBaseStr+"btnDcPurchase");
                    cboSalesExecutive=document.getElementById(pageCtrlBaseStr+"cboSalesExecutive");
                    
                    
                }
  
  
  
  function fnopenexecutive()              
  {
      window.open("../Masters/Executive.aspx?id=0&name=" + document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch").value );   
  }
  
 
                
  function fnothergrid()
   {
     var strerrmsg="";
     
        cboOthercharge=document.getElementById(pageCtrlBaseStr+"cboOthercharges");
         txt_Amount=document.getElementById(pageCtrlBaseStr+"txtAmount");
       if(cboOthercharge.value=="-1")
          strerrmsg+="OtherCharges \n";
       
       if(txt_Amount.value=="")
          strerrmsg+="Amount \n";
            
            if(strerrmsg!="")
               {
                  alert("Enter Valid Data for.\n" +strerrmsg);
                  return false;
               }
               else
                  return true;
   }

function fnExecutiveAssign(result)
{
    
//    cboSalesExecutive=document.getElementById(pageCtrlBaseStr+"cboSalesExecutive");
//    cboSalesExecutive.value=CustID;

    var strid= result.split(":");
    document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").value=strid[0];
    document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch").value=strid[1];
    

}

function fnExecutivePopup()
{
    window.open("../General/GN_ExecutiveSearch.aspx?pathflag=1"); 
}

function fnCustomerSearch(flag)
  {
      if(flag==1)
     window.open("../General/GN_CustomerPopup.aspx?pathflag=1"); 
     if(flag==2)
     window.open("../Masters/Customer.aspx?popup=1&custname=" + document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").value); 
     if(flag==3)
     window.open("../Masters/Item.aspx?popup=1"); 
  }
  
  function fncustomerAssign(result)
  {
    var strcustomerid= result.split(":");
    txtcustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
    txt_customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
    txtcustomerID.value=strcustomerid[0];
    txt_customer.value=strcustomerid[1];
    fncustomerselected();
  }


function fncustomerselected()
{
    fnElements();
   
    clearboxes();
       
    if (gv_ID!=null)
   {  
        if (gv_ID.rows.length > 1)
        { 
            var r;
            if (cboBillAgainst.value!="1")
            {
                r = confirm("Data Entered will be cleared. Do you want to continue?")
            }
            else
            {
                r = confirm("Data Entered will be changed according to the customer selected. Do you want to continue?")
            }
            if (r == true)
                {
                    hidcustomerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
                    postBackHiddenField(pageCtrlBaseStr+'customerselected');
                    
                }
            else
                {
                    document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value = "";
                    document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").value = "";
                    return false;
                }
        }   
        else
        {
            hidcustomerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
        }
    
   } 
}
                
                
                
                
          function fnvalidate()
       
           { 
              var strerrmsg="";
              strmessage = "";
              fnElements();
             
             
                    if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
                        strerrmsg+="Customer\n";
                        
                     if(trimAll(hidcustomerid.value) =="")
                        if(strerrmsg=="") 
                        strerrmsg+="Customer\n";
             
                     if(trimAll(txtDate.value)=="") 
                        strerrmsg+="Date\n";
                        
                        if (cboBillAgainst.value!="4" && cboBillAgainst.value!="1")
                        { 
                        
                            if(gv_ID==null)
                            strerrmsg+="Add invoice details to the grid\n";
                            if (gv_ID!=null)
                                {  
                                    if (gv_ID.rows.length<=1)
                                    strerrmsg+="Add invoice details to the grid\n";
                                } 
                        }
                    
                        if(document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").value=="")              
                        strerrmsg+="Sales Executive\n";
                    
                    if (cboBillAgainst.value=="4")
                        { 
                        
                            if(gv_ID==null)
                            {
                                if(gvLabour==null)
                                {
                                    strerrmsg+="Invoice details and labour charges both are empty\n";
                                }
                            }
                                    
                            if (gv_ID!=null)
                                {  
                                    if (gv_ID.rows.length<=1 )
                                        {
                                            if(gvLabour==null)
                                            {
                                                strerrmsg+="Invoice details and labour charges both are empty\n";
                                             }
                                         }
                                } 
                        }
                    
                    if (cboBillAgainst.value=="1")
                        { 
                        
                            if(gv_ID==null)
                            {
                                if(gvlabourentry==null)
                                {
                                    strerrmsg+="Invoice details and labour charges both are empty\n";
                                }
                            }
                                    
                            if (gv_ID!=null)
                                {  
                                    if (gv_ID.rows.length<=1 )
                                        {
                                            if(gvlabourentry.rows.length<=1)
                                            {
                                                strerrmsg+="Invoice details and labour charges both are empty\n";
                                             }
                                         }
                                } 
                        }
                    
                    
                    
                     
                    if(trimAll(cboInvoiceType.value)=="-1")
                        strerrmsg+="Invoice Type\n";
                        
                      if(cboBillAgainst.value=="1" || cboBillAgainst.value=="2")   
                     {
                        if(trimAll(cboStockPoint.value)=="-1")
                        strerrmsg+="Stock Point\n";
                     }
                     
                    if(trimAll(cboBillAgainst.value)=="-1")
                        strerrmsg+="Bill Against\n";
                    if (ChkIsVat.checked==false)    
                    {
                        if(trimAll(cboTax.value)=="-1")
                        strerrmsg+="Tax\n";
                     }
                    
                   if(trimAll(hid_Date.value)!="" && trimAll(txtDate.value)!="" ) 
                     if(fnCompareDt(txtDate.value,hid_Date.value)==1)
                      strerrmsg+="Invoice Date should be Less than or Equal to Current Date\n";
                     
                     
                         
                    var tc= txtRemarks.value.length
                    if(tc>1000) 
                     strerrmsg+="Enter Reamarks length with in 1000 Characters";
                   
                      
                     if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                        return true;
     
          }
          
          
          
          function BillAgainstChanged()
          {
          
            cboBillAgainst=document.getElementById(pageCtrlBaseStr+"cboBillAgainst");
            cboStockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
            txtReference=document.getElementById(pageCtrlBaseStr+"txtReference");                                              
            pLabour=document.getElementById(pageCtrlBaseStr+"pLabour");
            btnnewitem=document.getElementById(pageCtrlBaseStr+"btnnewitem"); 
            btnDcPurchase=document.getElementById(pageCtrlBaseStr+"btnDcPurchase");
            btnnew=document.getElementById(pageCtrlBaseStr+"btnnew");
             pnlFOURTHLEVEL=document.getElementById(pageCtrlBaseStr+"pnlFOURTHLEVEL");   
            
            if (cboBillAgainst.value=="1")
            {
                txtReference.disabled = true;
                if(document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode").value=="1")
                {
                    document.getElementById(pageCtrlBaseStr+"btnnew").style.display = "none";     
                    document.getElementById(pageCtrlBaseStr+"btnSearch").style.display = "none";
                }
                else
                {
                    document.getElementById(pageCtrlBaseStr+"btnnew").style.display = "table-cell";
                       
                
                }
          
            }
            else
            {
                txtReference.disabled = false;
                btnnew.style.display = "none";
                if(document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode").value=="1")
                 {
                    document.getElementById(pageCtrlBaseStr+"btnSearch").style.display = "none";                 
                 }
            }
          var gv_ID1=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
          
          pnlFOURTHLEVEL
          
          if (cboBillAgainst.value=="1")
            {
                pnlFOURTHLEVEL.style.display="table-cell";
            }
            else
            {
                pnlFOURTHLEVEL.style.display="none";
            }
          
          if (cboBillAgainst.value=="4")
            {
                pLabour.style.display="table-cell";
            }
            else
            {
                pLabour.style.display="none";
            }
          
          if (cboBillAgainst.value=="1" || cboBillAgainst.value=="2")
          {
            cboStockPoint.disabled=false;          
          }
          else
          {
            cboStockPoint.disabled=true;          
          }
          
          
            postBackHiddenField(pageCtrlBaseStr+"hidBAChange");
          
          }
          
          
           function cbovatED()
         
           
                     {
                        var chk_Vat= document.getElementById(pageCtrlBaseStr+"chkIsVat")
                        var cbo_Tax=document.getElementById(pageCtrlBaseStr+"cboTax")
                        var Hid_ChangeIndex=document.getElementById(pageCtrlBaseStr+"Hid_ChangeIndex")
                        var gv_ID1=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                         if(chk_Vat.checked==false)
                         {
                           cbo_Tax.disabled=false;
                             postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
                             return true;
                           
                         }
                  
                         else
                         {
                         cbo_Tax.disabled=true;         
                         postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
                         return true;
                         }
                         return false;
                    }
          
          
          
          function invtypechange()
          {
            cboInvoiceType=document.getElementById(pageCtrlBaseStr+"cboInvoiceType");
            var pnlCredit=document.getElementById(pageCtrlBaseStr+"pnlCredit");
            var pnlCash=document.getElementById(pageCtrlBaseStr+"pnlCash");
            if (cboInvoiceType.value=="-1")
            {
                pnlCredit.style.display = "none"
                pnlCash.style.display = "none"
            }
            else if(cboInvoiceType.value=="1")    
            {
                pnlCredit.style.display = "none"
                pnlCash.style.display = "table-cell"
                
            }
            else if(cboInvoiceType.value=="2")    
            {
                pnlCredit.style.display = "table-cell"
                pnlCash.style.display = "none"
            
            }
            else if (cboInvoiceType.value=="3")    
            {
                pnlCredit.style.display = "none"
                pnlCash.style.display = "none"
            }
          }
          
          
          
          
          
           function CallWebMethod(methodType)
            {
                 lblMsg=document.getElementById("lblmsg");
                 lblMsg.innerText ="";
                
                 var stractive=true;
                 var strinactive=false;
                 
                 fnElements();
                 
                                  
                 var strparam="";
                 
                  switch(methodType)
                      {
                          case "insert":
                          
                                var isvat = 0
                                
                                if (ChkIsVat.checked==true)
                                    isvat = 1
                          
                                ModeFlag=true;
                                strparam = fnconcat("SaleID" , OleDbTypeBigInt  ,0,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hidpyear.value,1);
                                strparam += fnconcat("No" , OleDbTypeBigInt  , 0,1);
                                strparam += fnconcat("Date" , OleDbTypeDBDate  , txtDate.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , "" + txtReference.value,1);      
                                strparam += fnconcat("CustomerID" , OleDbTypeBigInt , hidcustomerid.value,1);
                                strparam += fnconcat("SaleType" , OleDbTypeInteger , cboInvoiceType.value,1);
                                strparam += fnconcat("Against" , OleDbTypeInteger , cboBillAgainst.value,1);
                                strparam += fnconcat("IsVat" , OleDbTypeInteger , isvat,1);
                                
                                 if(cboTax.value!="-1" && isvat==0)
                                {
                                    strparam += fnconcat("TaxID" , OleDbTypeInteger , cboTax.value,1); 
                                }
                                else
                                {
                                    strparam += fnconcat("TaxID" , OleDbTypeInteger , "",1); 
                                }                               
                                
                                strparam += fnconcat("ServiceTaxPercent" , OleDbTypeNumeric , hidservicetaxpercent.value,1); 
                                                              
                                if (cboBillAgainst.value=="1" || cboBillAgainst.value=="2")
                                {                                   
                                    strparam += fnconcat("StockPointID" , OleDbTypeInteger , cboStockPoint.value,1);                                    
                                }
                                else
                                {
                                    strparam += fnconcat("StockPointID" , OleDbTypeInteger , "",1);                                    
                                }
                                
                                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric ,"totqty",1);
                                strparam += fnconcat("TotalAmount" , OleDbTypeCurrency ,"totamt",1);
                                strparam += fnconcat("TotalServiceAmount" , OleDbTypeCurrency ,"totseramt",1);                                                                
                                strparam += fnconcat("TotalServiceTaxAmount" , OleDbTypeCurrency ,"totsertaxamt",1);                                                                
                                strparam += fnconcat("TotalTaxAmount" , OleDbTypeCurrency ,"tottaxamt",1);                                
                                strparam += fnconcat("TotalOtherAmount" , OleDbTypeCurrency ,"tototheramt",1);
                                strparam += fnconcat("SubTotalAmount" , OleDbTypeCurrency ,"totsubamt",1);
                                strparam += fnconcat("RoundOff" , OleDbTypeCurrency ,"totrndoff",1);
                                strparam += fnconcat("GrandTotalAmount" , OleDbTypeCurrency ,"totgrdamt",1);                                                                
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txtRemarks.value),1);      
                                strparam += fnconcat("FAVoucherID" , OleDbTypeBigInt , 0,1);                          
                                strparam += fnconcat("CreatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                                strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger  ,"empid",1);
                                strparam += fnconcat("UpdatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                                strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeInteger  ,"empid",1);
                                strparam += fnconcat("SalesExecutiveID" , OleDbTypeInteger  ,document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").value,0);
                                
                                

                                                                                                                                   
                           
                               return strparam + "^" + hidqtyoverride.value;
                               break;
                         
                              
                        case "update":
                                var isvat = 0
                                
                                if (ChkIsVat.checked==true)
                                    isvat = 1
                          
                                ModeFlag=true;
                                strparam = fnconcat("SaleID" , OleDbTypeBigInt  ,hidpb.value,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hidpyear.value,1);
                                strparam += fnconcat("No" , OleDbTypeInteger  , 0,1);
                                strparam += fnconcat("Date" , OleDbTypeDBDate  , txtDate.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  ,"" + txtReference.value,1);      
                                strparam += fnconcat("CustomerID" , OleDbTypeBigInt , hidcustomerid.value,1);
                                strparam += fnconcat("SaleType" , OleDbTypeInteger , cboInvoiceType.value,1);
                                strparam += fnconcat("Against" , OleDbTypeInteger , cboBillAgainst.value,1);
                                strparam += fnconcat("IsVat" , OleDbTypeInteger , isvat,1);
                                 if(cboTax.value!="-1" && isvat==0)
                                {
                                    strparam += fnconcat("TaxID" , OleDbTypeInteger , cboTax.value,1); 
                                }
                                else
                                {
                                    strparam += fnconcat("TaxID" , OleDbTypeInteger , "",1); 
                                }                               
                                    
                                strparam += fnconcat("ServiceTaxPercent" , OleDbTypeNumeric , hidservicetaxpercent.value,1); 
                                
                                if (cboBillAgainst.value=="1" || cboBillAgainst.value=="2")
                                {                                   
                                    strparam += fnconcat("StockPointID" , OleDbTypeInteger , cboStockPoint.value,1);                                    
                                }
                                else
                                {
                                    strparam += fnconcat("StockPointID" , OleDbTypeInteger , "",1);                                    
                                }
                                
                                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric ,"totqty",1);
                                strparam += fnconcat("TotalAmount" , OleDbTypeCurrency ,"totamt",1);
                                strparam += fnconcat("TotalServiceAmount" , OleDbTypeCurrency ,"totseramt",1);                                
                                strparam += fnconcat("TotalServiceTaxAmount" , OleDbTypeCurrency ,"totsertaxamt",1);                                                                
                                strparam += fnconcat("TotalTaxAmount" , OleDbTypeCurrency ,"tottaxamt",1);                                
                                strparam += fnconcat("TotalOtherAmount" , OleDbTypeCurrency ,"tototheramt",1);
                                strparam += fnconcat("SubTotalAmount" , OleDbTypeCurrency ,"totsubamt",1);
                                strparam += fnconcat("RoundOff" , OleDbTypeCurrency ,"totrndoff",1);
                                strparam += fnconcat("GrandTotalAmount" , OleDbTypeCurrency ,"totgrdamt",1);                                                                
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txtRemarks.value),1);      
                                strparam += fnconcat("FAVoucherID" , OleDbTypeBigInt , 0,1);                          
                                strparam += fnconcat("CreatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                                strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger  ,"empid",1);
                                strparam += fnconcat("UpdatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                                strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeInteger  ,"empid",1);
                                strparam += fnconcat("SalesExecutiveID" , OleDbTypeInteger  ,document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").value,0);

                               return strparam + "^" + hidqtyoverride.value;
                               break;
                         
                         case "delete":
                                 ModeFlag=true;
                               strparam = fnconcat("SaleID" , OleDbTypeBigInt  ,hidpb.value,0);
                               return strparam;
                               break;
                              
                           case "Search":                                                                 
                                    return "../Search/Search2005.aspx?tgnm=sr_invoice";
                                break;
                               
                            case "Report":
                              window.open("../Reports/RP_SalesInvoiceReg.aspx");
                              break;
                             
                        case "print":
                               window.open("../Reports/RP_SalesInvoice.aspx?SaleID="+hidpb.value);
                               break;
                      }
        
            }
            
            
            function fnGeneral()
            {

            }
            function fnInsert(result)
             { 
 
              var lblMsg=document.getElementById("lblmsg");
              if(result== -1  ||  result==-100)
              {
                  if(result!="-1")
                  fnDisErr("Sales Invoice : "+result, 1, "Insertion", "Inserted" ,lblMsg );
                  else
                  fnDisErr("Sales Invoice ",result, "Insertion", "Inserted" ,lblMsg );
              }
              else
              {
                  if(result.indexOf(":")!="-1")
                  {
                           var dcid = new Array();
                            dcid= result.split(":");                            
                            txt_VNO=document.getElementById(pageCtrlBaseStr+"txtVNO");   
                            txt_VNO.value = dcid[1]
                          hiddc=document.getElementById(pageCtrlBaseStr+"hidpb");
                          hiddc.value =  dcid[0];
                          lblMsg.innerHTML ="<b>New  Sales Invoice :"+ dcid[1]+ " </b>  Successfully Saved."
                          
                          fnclear();
                          fnAddctrlSetting();
                  }
                 else
                          lblMsg.innerText=result;
              }
             

           }
              

        function fnUpdate(result)
          {
              lblMsg=document.getElementById("lblmsg");
               
              if(result== -1  ||  result==-100)
              {
               fnDisErr("Sales Invoice", result, "Updation", "Updated",lblMsg  );
               fnusrctrl_moddelBlock();
               }
               else
               {
                    if(result=="1")
                      {
                      fnDisErr("Sales Invoice", result, "Updation", "Updated",lblMsg  );
                       fnctrlSetting();
                     }
                 else
                      lblMsg.innerText=result;
              }
            
          }

//        function fnDelete(result)
//          {
//                 lblMsg=document.getElementById("lblmsg");
//                 fnDelDisErr("Invoice", result, "Deletion", "Deleted",lblMsg  );
//          }
        
         function fnDelete(result)
            {
                var lblMsg=document.getElementById("lblmsg");
                if(!isNaN(result))
                fnDelDisErr("Invoice", result, "Deletion", "Deleted",lblMsg);
                else
                fnDelErr("Invoice",lblMsg);
            }
            
         function fnclear()
           {    
                   fnElements();
                  
                  
                   if  (ModeFlag==false)
                   {
                       txtVNO.value = "";
                       txtDate.value = "";
                      // txtCustomer.value = "";
                       txtReference.value = "";
                       txtRemarks.value = "";
                       hidpb.value = "0";
                       hidbranch.value = "";
                       hidpyear.value = "";
                       hidcustomerid.value = "";                       
                       txt_Amount.value = "";                      
                      cboInvoiceType.value = "-1";
                      invtypechange();
                      ChkIsVat.style.display="table-cell";
                       ChkIsVat.checked=true;
                   //    alert(cboStockPoint.options.length);
                       if(cboStockPoint.options.length==2)
                       cboStockPoint.selectedIndex=1;
                       else
                       cboStockPoint.value = "-1";
                       cboBillAgainst.value = "1";
                       cboBillAgainst.disabled=false;
                       cboTax.value = "-1";
                       cboTax.disabled=true;
                       hidqtyvalidateresult=0;
                       document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value="";
                       document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").value="";
                      cboBillAgainst.disabled = false;
                       document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").disabled=false;
                        document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_lstitems").disabled=false;
                        
                        document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_id").value="";
                        document.getElementById(pageCtrlBaseStr+"ExecutiveSearch_txtsearch").value="";
    
                        document.getElementById(pageCtrlBaseStr+"btnnew").style.display = "table-cell";     
                        document.getElementById(pageCtrlBaseStr+"btnSearch").style.display = "table-cell";
                                 
                      bolformreset = true
                       document.getElementById(pageCtrlBaseStr+"btnSalesNew").disabled = false;     
                 document.getElementById(pageCtrlBaseStr+"btnSearchExe").disabled = false;     
                 document.getElementById(pageCtrlBaseStr+"btnnew").disabled = false;     
                 document.getElementById(pageCtrlBaseStr+"btnSearch").disabled = false;   
              
                document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").className = "txtbox"
                      
                 var  GridBtnAdd =document.getElementById( pageCtrlStrLabour + "GridView_btnAdd");
                 if(GridBtnAdd!=null)
                 GridBtnAdd.style.display="table-cell";
                 
                 var GridBtnUpdate =document.getElementById( pageCtrlStrLabour + "GridView_btnUpdate");
                 if(GridBtnUpdate!=null)
                 GridBtnUpdate.style.display="none";
                 
                 var GridBtnClear=document.getElementById( pageCtrlStrLabour + "btnClear");
                 if(GridBtnClear!=null)
                 GridBtnClear.style.display="table-cell";
                    
                    
                    
                    
                    
                    
                    
                 GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
                 if(GridBtnAdd!=null)
                 GridBtnAdd.style.display="table-cell";
                 
                 GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
                 if(GridBtnUpdate!=null)
                 GridBtnUpdate.style.display="none";
                 
                 GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
                 if(GridBtnClear!=null)
                 GridBtnClear.style.display="table-cell";
                 
                  postBackHiddenField(pageCtrlBaseStr+'formreset');
                 return;
                 } 
                  else
                  {     
                    if (gv_ID!= null)
                   {
                    for(i=0;i<gv_ID.rows.length;i++)
                   {
                   gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-1).style.display="none";
                   gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-2).style.display="none";
                    }
                      gv_ID.disabled=true;
                    }


                if (gvlabourentry!= null)
                   {
                    for(i=0;i<gvlabourentry.rows.length;i++)
                   {
                   gvlabourentry.rows(i).cells(gvlabourentry.rows(i).cells.length-1).style.display="none";
                   gvlabourentry.rows(i).cells(gvlabourentry.rows(i).cells.length-2).style.display="none";
                    }
                      gvlabourentry.disabled=true;
                    }



                
                    
                 var  GridBtnAdd =document.getElementById( pageCtrlStrLabour + "GridView_btnAdd");
                 if(GridBtnAdd!=null)
                 GridBtnAdd.style.display="none";
                 
                 var GridBtnUpdate =document.getElementById( pageCtrlStrLabour + "GridView_btnUpdate");
                 if(GridBtnUpdate!=null)
                 GridBtnUpdate.style.display="none";
                 
                 var GridBtnClear=document.getElementById( pageCtrlStrLabour + "btnClear");
                 if(GridBtnClear!=null)
                 GridBtnClear.style.display="none";
                    
                    
                    
                    
                    
                    
                    
                 GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
                 if(GridBtnAdd!=null)
                 GridBtnAdd.style.display="none";
                 
                 GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
                 if(GridBtnUpdate!=null)
                 GridBtnUpdate.style.display="none";
                 
                 GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
                 if(GridBtnClear!=null)
                 GridBtnClear.style.display="none";
                 
                 
                var grdOthercharge1 =document.getElementById( pageCtrlBaseStr + "grdOthercharge");
                    
                    
               if (grdOthercharge1 != null)
              {     
                  for(i=0;i<grdOthercharge1.rows.length;i++)
                   {
                   grdOthercharge1.rows(i).cells(grdOthercharge1.rows(i).cells.length-2).style.display="none";
                   grdOthercharge1.rows(i).cells(grdOthercharge1.rows(i).cells.length-1).style.display="none";
                    }
                    grdOthercharge1.disabled=true;
             }   
             
                  btnOtherGridAdd.disabled = true;
                   
                   if (btnOtherGridUpdate!=null)
                    btnOtherGridUpdate.disabled = true;
                    
                    btnOtherGridReset.disabled = true;
                    cboOthercharge.disabled = true;
                    txt_Amount.disabled = true;
                    ChkIsVat.style.display="none";
             
              if(gvtax!=null)
                     gvtax.disabled = true;
                     
                     
              if(gvLabour!=null)
                gvLabour.disabled = true
                
                if(gvtotal!=null)
                    gvtotal.disabled = true
                     
                     cboTax.disabled = true;
                     cboBillAgainst.disabled=true;
                 
                 btn_InvNo=document.getElementById(Gridctrlstr+"btn_InvNo");
                 btn_InvNo.style.display="none";
                 btn_Item=document.getElementById(Gridctrlstr+"btn_Itm");
                 btn_Item.style.display="none";
                 
                 document.getElementById(pageCtrlBaseStr+"btnSalesNew").disabled = true;     
                 document.getElementById(pageCtrlBaseStr+"btnSearchExe").disabled = true;     
                 document.getElementById(pageCtrlBaseStr+"btnnew").disabled = true;     
                 document.getElementById(pageCtrlBaseStr+"btnSearch").disabled = true;  
                 document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").disabled=true; 
}
              fnusctrl_Clear();
}
             

 function assigndate()
 {
    fnElements();
    if(bolformreset == true )
    document.getElementById(pageCtrlBaseStr+"txtDate").value = document.getElementById(pageCtrlBaseStr+"hidDate").value;
    bolformreset = false
 }
 
              
 