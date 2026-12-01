// JScript File


// JScript File
var strerrmsg;
var transactionctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=transactionctrl +"_" + contentholder+"_";

 
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_";
  var usrctrlPartNumber;
  var usrctrlPartNumberid;
  var usrctrlItem;
  var usrctrlItemid;
  var hidPartNumber;
  var hidItem;
  var hidExecutive;
  var hidExecName;
  var usrctrlExec;
  var usrctrlExecid;
  var strCheckParam;
  var usrctrlCustomer;
  var hidCustomer;
  var usrctrlForm;
  var usrctrlFormid;
  var hidFormID;
  var hidForm;
  var hidPOItem;
  var usrctrlPOItem;
  var chkDetail;
  var txtItem;
  var btnname;
  var hidbr;
  var hidCusbranch;

                function fnElements()
                {    
                       usrctrlPartNumber=document.getElementById(pageCtrlBaseStr+"usrctrlPartNumber_txtsearch");
                       usrctrlPartNumberid=document.getElementById(pageCtrlBaseStr+"usrctrlPartNumber_id");
                       usrctrlItem=document.getElementById(pageCtrlBaseStr+"usrctrlItem_txtsearch");
                       usrctrlItemid=document.getElementById(pageCtrlBaseStr+"usrctrlItem_id");
                       usrctrlItemidList=document.getElementById(pageCtrlBaseStr+"usrctrlItem_lstitems");
                       usrctrlExec=document.getElementById(pageCtrlBaseStr+"usrctrlExec_txtsearch");
                       usrctrlExecid=document.getElementById(pageCtrlBaseStr+"usrctrlExec_id");
                       usrctrlForm=document.getElementById(pageCtrlBaseStr+"usrctrlForm_txtsearch");
                       usrctrlFormid=document.getElementById(pageCtrlBaseStr+"usrctrlForm_id");
                       hidPartNumber=document.getElementById(pageCtrlBaseStr+"hidPartNumber");
                       hidItem=document.getElementById(pageCtrlBaseStr+"hidItem");
                       hidExecutive=document.getElementById(pageCtrlBaseStr+"hidExec");
                       hidExecName=document.getElementById(pageCtrlBaseStr+"hidExecname");
                       hidItemID=document.getElementById(pageCtrlBaseStr+"hidItemID");
                       hidFormID=document.getElementById(pageCtrlBaseStr+"hidFormID");
                       hidForm=document.getElementById(pageCtrlBaseStr+"hidForm");
                       usrctrlPOItem=document.getElementById(pageCtrlBaseStr+"usrctrlPOItem_txtsearch");
                       chkDetail=document.getElementById(pageCtrlBaseStr+"chkIsDetailed");
                       hidPOItem=document.getElementById(pageCtrlBaseStr+"hidPOItem");
                       txtItem=document.getElementById(pageCtrlBaseStr+"txtItem");
                       btnname=document.getElementById(pageCtrlBaseStr+"btnname");
                       hidCusbranch=document.getElementById(pageCtrlBaseStr+"hidCusbranch");
                }
                
                
         function fnItemselected()
        {
            fnElements();
            var ItemPartNumber =new Array();
            var strSplitTxt=usrctrlItem.value;
            ItemPartNumber=strSplitTxt.split(",");
            //usrctrlPartNumber.value = ItemPartNumber[1];
            usrctrlItem.value = ItemPartNumber[0];
            //hidPartNumber.value = ItemPartNumber[1];
            hidItem.value =ItemPartNumber[0];
        }
        
        
         
           function fnItemselectedPart()
        {
           
            fnElements();
            usrctrlItem.disabled = false; 
            var ItemPartNumber =new Array();
            var strSplitTxt=usrctrlPartNumber.value;
            ItemPartNumber=strSplitTxt.split(",");
            usrctrlPartNumber.value = ItemPartNumber[0];
            usrctrlItem.value = ItemPartNumber[1];
            hidPartNumber.value = ItemPartNumber[0];
            hidItem.value =ItemPartNumber[1];
            hidItemID.value=usrctrlPartNumberid.value;
            usrctrlItem.disabled = true;
           
        }
        
         function fnPartNumberValidate()
        {
            fnElements();
            txt_ParamPart=document.getElementById(pageCtrlBaseStr+"usrctrlPartNumber_webfnparam");
            if(trimAll(txt_ParamPart.value)=="")
            //if(trimAll(usrctrlPartNumber.value)=="")
            {
                hidPartNumber.value="";
                hidItem.value="";
                hidItemID.value="";
               // txtItem.value="";
                usrctrlItem.value="";
                 usrctrlItem.disabled = false;
                 usrctrlItemid.value="";
//                usrctrlPartNumberid.value="";
//                usrctrlItem.value="";
//                usrctrlItemid.value="";
//                txt_ItemList=document.getElementById(pageCtrlBaseStr+"usrctrlItem_lstitems");
//                txt_ItemList.disabled=false;
//                usrctrlItem.disabled=false;
                
            }   
                
        }
        
        function fnItemValidate()
        {
            fnElements();
            usrctrlItem=document.getElementById(pageCtrlBaseStr+"usrctrlItem_txtsearch");
            if(trimAll(usrctrlItem.value)=="")
            {
            hidItem.value="";
            }
         }
        
         function fnExecutiveSelected()
        {
            usrctrlExecutive=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch"); 
            hidExecutive=document.getElementById(pageCtrlBaseStr+"hidSupplier");
            hidExecutive.value = usrctrlExecutive.value; 
        }
        function fnExecSelected()
        {
             usrctrlExec=document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_txtsearch");
             usrctrlExecid=document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_id");      
             hidexecutiveid=document.getElementById(pageCtrlBaseStr+"hidexecutiveid");
             hidexecutivename=document.getElementById(pageCtrlBaseStr+"hidexecutivename");
             hidexecutiveid.value =usrctrlExecid.value;
             hidexecutivename.value =usrctrlExec.value; 
        }
        
        
        
        
        function fnFormSelected()
        {
            fnElements();           
            hidFormID.value =usrctrlFormid.value;
            hidForm.value =usrctrlForm.value; 
        }
         
        function fnCustomerSelected()
        {

          //txt_Param=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_webfnparam");
          usrctrlCustomer=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
         // CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
          hidCustomer=document.getElementById(pageCtrlBaseStr+"hidSupplier");
          hidbr=document.getElementById(pageCtrlBaseStr+"hidbr");
          hidCustomer.value=usrctrlCustomer.value;
          //hidbr.value=CustomerID.value;
//          if(hidCustomer.value!="")
//          {
//          txt_Param.value =hidbr.value; 
// 
//           fnCallWS("Searchlist", strparam, "GetCusBr", "Cusbrresult")
//           }
        }
        
//        function Cusbrresult(result)
//        {
//        
//         var res = result;
//         hidCusbranch=document.getElementById(pageCtrlBaseStr+"hidCusbranch");
//         hidCusbranch.value= res;
//         
//        }
        
         function fnMachineSelected()
        {
        
          usrctrlMachine=document.getElementById(pageCtrlBaseStr+"usrctrlMachine_txtsearch");
          hidMachine=document.getElementById(pageCtrlBaseStr+"hidMachine");
          hidMachine.value=usrctrlMachine.value;
        
        }
         
         
        function fnSupplierSelected()
        {
        
          usrctrlSupplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
          hidSupplier=document.getElementById(pageCtrlBaseStr+"hidSupplier");
          hidSupplier.value=usrctrlSupplier.value;
        
        }
        function fnCustomerSearch(flag)
        {
            if(flag==1)
                window.open("../General/GN_CustomerPopup.aspx?pathflag=1"); 
            if(flag==2)
                window.open("../Masters/Customer.aspx?popup=1&custname=" + document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").value );
            if(flag==3)
                window.open("../Masters/Item.aspx?popup=1"); 
        }
  
   function fnNameSearch()
        {
         cboReceivedFrom=document.getElementById(pageCtrlBaseStr+"cboReceivedFrom");
            if(cboReceivedFrom.value=="1")
               window.open("../General/GN_SupplierPopup.aspx?pathflag=1"); 
            if(cboReceivedFrom.value=="2")
                window.open("../General/GN_CustomerPopup.aspx?pathflag=1");
            if(cboReceivedFrom.value=="3")
                window.open("../General/GN_ExecutivePopup.aspx?pathflag=1"); 
//            if(flag==2)
//                {
//                    if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="")
//                    window.open("../Masters/Customer.aspx?popup=1&custname=" + document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").value); 
//                    else
//                    window.open("../Masters/Customer.aspx?id="+document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value+"&PopID="+1);
//                }
        }
        
  
      
        
        function fnCheck()
        {
              fnElements();     
              chkReportType=document.getElementById(pageCtrlBaseStr+"chkIsDetailed"); 
              if(chkReportType.checked==true)
              { 
                  usrctrlItem.disabled = false;
                  usrctrlPartNumber.disabled=false; 
                  txt_ItemList=document.getElementById(pageCtrlBaseStr+"usrctrlItem_lstitems");
                  txt_ItemList.disabled=false;
                  txt_PartList=document.getElementById(pageCtrlBaseStr+"usrctrlPartNumber_lstitems");
                  txt_PartList.disabled=false; 
              }
              else
              {
                 usrctrlItem.disabled = true;
                 usrctrlPartNumber.disabled=true;    
              
              }    
        }
        
        function fnsplock()
        {
             cboVType=document.getElementById(pageCtrlBaseStr+"cboVType");
             cboStockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
             PurVoucherType=document.getElementById(pageCtrlBaseStr+"PurVoucherType");
             cboE1voucher=document.getElementById(pageCtrlBaseStr+"cboE1voucher");
             
             if(cboVType.value == 2)
             {
                cboStockPoint.disabled = false;
               cboE1voucher.style.display ="table-cell";
               PurVoucherType.style.display ="table-cell";
             }
             else
             {
                cboStockPoint.disabled = true;
                cboE1voucher.style.display ="none";
                PurVoucherType.style.display ="none";
             }
             
        }     
        
        
        function fnsupplierAssign(result)
{

   if(result!=1)
    {
      var strsupplierid= result.split(":");
      txt_SupplierID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
      txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
      txt_SupplierID.value=strsupplierid[0];
      txt_Supplier.value=strsupplierid[1];
     
      fnSupplierSelected();
    }  
}


  function fnExecutiveAssign(result)
{
if (result!=1)
{
var ExecutiveID=result.split(":");
txt_ExecutiveID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
txt_Executive=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
txt_ExecutiveID.value=ExecutiveID[0];
txt_Executive.value=ExecutiveID[1];
fnExecutiveSelected();
}
}

  function fncustomerAssign(result)
  {
   if(result!=1)
        {
            var strCustomerid= result.split(":");
//            hid_customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
            txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
            txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
            //hidbr=document.getElementById(pageCtrlBaseStr+"hidbr");
            txt_CustomerID.value=strCustomerid[0];
            //hid_customerid.value=strCustomerid[0];
            txt_Customer.value=strCustomerid[1];
            //hidbr.value=strsupplierid[2];
            fnCustomerSelected();
        }
  }



////function fnSupplierselected()
////{

////    fnElements();
////   
////    usrctrlSupplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
////          hidSupplier=document.getElementById(pageCtrlBaseStr+"hidSupplier");
////          hidSupplier.value=usrctrlSupplier.value;
////   

//    hidSupplierID.value=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value;
//    hidSupplierName.value=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value;
//    txt_SupplierID.value = document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value; 
//    
//     
//      strparam = fnconcat("SupplierID" , OleDbTypeInteger  ,txt_SupplierID.value,0);   
//      fnCallWS("PurchaseOrderService",strparam,"GetSupplierGST","fnSupplierGST")
//}

        
        
        function fnSuCuExe(flag)
        { 
            cboReceivedFrom=document.getElementById(pageCtrlBaseStr+"cboReceivedFrom");
            txtName=document.getElementById(pageCtrlBaseStr+"txtName");
            txt_Param=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_webfnparam");
            usrctrlSupplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
            hidSupplier=document.getElementById(pageCtrlBaseStr+"hidSupplier");
            btnname=document.getElementById(pageCtrlBaseStr+"btnname");
            if(flag==1)
            {
                if(cboReceivedFrom.value=="4")
                {
                      usrctrlSupplier.value="";
                      hidSupplier.value="";
                      usrctrlSupplier.style.display ="none";
                       txtName.style.display ="table-cell";
                       btnname.style.display="none";
                      //postBackHiddenField(pageCtrlBaseStr+'hidGenChange');
                }
                else if(cboReceivedFrom.value=="0")
                {
                    usrctrlSupplier.disabled=true;
                    txtName.style.display ="none";
                    usrctrlSupplier.value="";
                    hidSupplier.value="";
                    usrctrlSupplier.style.display ="table-cell";
                    btnname.style.display="none";
                }
              else if(cboReceivedFrom.value=="2")
                {
                    txt_Param.value="," + cboReceivedFrom.value;
                    txtName.style.display ="none";
                    txtName.value="";
                    usrctrlSupplier.disabled=false;
                    usrctrlSupplier.style.display ="table-cell";
                    btnname.style.display="table-cell";
 usrctrlSupplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
                    if(trimAll(usrctrlSupplier.value)=="")
                    {
                      hidSupplier.value="";
                     }
                    
                }
            
            
                else
                {
                  
                    txt_Param.value="," + cboReceivedFrom.value;
                    txtName.style.display ="none";
                    txtName.value="";
                    usrctrlSupplier.disabled=false;
                    usrctrlSupplier.style.display ="table-cell";
                    btnname.style.display="none";
 usrctrlSupplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
                    if(trimAll(usrctrlSupplier.value)=="")
                    {
                      hidSupplier.value="";
                     }
                    
                }
           } 
           else if(flag==2)
           {
              if(cboReceivedFrom.value=="4")
                {
                      usrctrlSupplier.value="";
                      hidSupplier.value="";
                      usrctrlSupplier.style.display ="none";
                      btnname.style.display="none";
                       txtName.style.display ="table-cell";
                      //postBackHiddenField(pageCtrlBaseStr+'hidGenChange');
                }
                else if(cboReceivedFrom.value=="0")
                {
                    usrctrlSupplier.disabled=true;
                    txtName.style.display ="none";
                    usrctrlSupplier.value="";
                    hidSupplier.value="";
                    usrctrlSupplier.style.display ="table-cell";
                    btnname.style.display="none";
                }
            
                 else if(cboReceivedFrom.value=="2")
                {
                   usrctrlSupplier.value="";
                    hidSupplier.value="";
                    txt_Param.value="," + cboReceivedFrom.value;
                    txtName.style.display ="none";
                    txtName.value="";
                    usrctrlSupplier.disabled=false;
                    usrctrlSupplier.style.display ="table-cell";
                    btnname.style.display="table-cell";
                }
                
                else
                {
                    usrctrlSupplier.value="";
                    hidSupplier.value="";
                    txt_Param.value="," + cboReceivedFrom.value;
                    txtName.style.display ="none";
                    txtName.value="";
                    usrctrlSupplier.disabled=false;
                    usrctrlSupplier.style.display ="table-cell";
                    btnname.style.display="none";
                    
                }
           
           }   
         }       
         function Receivedchange()
         {
            cboReceivedFrom=document.getElementById(pageCtrlBaseStr+"cboReceivedFrom");
            txtName=document.getElementById(pageCtrlBaseStr+"txtName");
            usrctrlSupplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
              hidSupplier=document.getElementById(pageCtrlBaseStr+"hidSupplier");
            if(cboReceivedFrom.value=="0")
            {
                usrctrlSupplier.disabled=true;
                usrctrlSupplier.value="";
                hidSupplier.value="";
                txtName.style.display ="none";
                //btnname.style.display="none";
                
            }
            else
            {
                if(cboReceivedFrom.value=="4")
                {
                      usrctrlSupplier.style.display ="none";
                      //btnname.style.display="none";
                      txtName.style.display ="table-cell";
                }

              else if(cboReceivedFrom.value=="2")
                {
                  txtName.style.display ="none";
                    usrctrlSupplier.disabled=false;
                    usrctrlSupplier.style.display ="table-cell";
                    //btnname.style.display="table-cell";
                    
                }

                else
                {
                    txtName.style.display ="none";
                    usrctrlSupplier.disabled=false;
                    usrctrlSupplier.style.display ="table-cell";
                    //btnname.style.display="none";
                }
            }    
         }       
           
        function fnBrExecutiveSelected()
        {
            fnElements();           
            hidExecutive.value =usrctrlExecid.value;
            hidExecName.value =usrctrlExec.value; 
            txt_Param=document.getElementById(pageCtrlBaseStr+"usrctrlExec_webfnparam");
            cboBranch=document.getElementById(pageCtrlBaseStr+"cboBranch");
            if (cboBranch.value=="-1")
            {
                txt_Param.value=",'"+"0'";
            }
            else
            {
               txt_Param.value=",'" +cboBranch.value + "'"; 
            }
            
                
            
            
        }  
        
        function fnbrchange()
        {
            fnElements();           
            hidExecutive.value ="";
            hidExecName.value ="";
            usrctrlExec.value=""             
        
        
        }
        
function fnPOItemSelected()
{
  fnElements();
  hidPOItem.value = document.getElementById(ctrlstr+"usrctrlPOItem_txtsearch").value;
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


function fnValidate()
{
    strerrmsg=""
    var hid_CurrDt=document.getElementById(ctrlstr+"hidCurrDt");
    var txt_Date=document.getElementById(ctrlstr+"txtDateFrom");     
    var txt_DateTo=document.getElementById(ctrlstr+"txtDateTo");     
    var txtDueFrom=document.getElementById(ctrlstr+"txtDueFrom");     
    var txtDueTo=document.getElementById(ctrlstr+"txtDueTo"); 
    var VoucherNoFrm=document.getElementById(ctrlstr+"txtNoFrom"); 
    var VoucherNoTo=document.getElementById(ctrlstr+"txtTo");
    
       if(trimAll(txt_Date.value)!="")
       {
      if(fnCompareDt(txt_Date.value,hid_CurrDt.value)==1)
          strerrmsg +="Date From should be Less than or equal to Current Date\n";
          }   
    
     if(trimAll(txt_DateTo.value)!="")
       {
       if(fnCompareDt(txt_DateTo.value,hid_CurrDt.value)==1)
          strerrmsg="Date To should be Less than or equal to Current Date\n";
       }
       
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
               strerrmsg+="Due Date From should be Less than Due Date To\n";
          
    }  
    
    if(trimAll(VoucherNoFrm.value)!="" && trimAll(VoucherNoTo.value)!="") 
{
if (parseInt(VoucherNoFrm.value) > parseInt(VoucherNoTo.value))
     strerrmsg=("No From Should be less than No To");
    }   
          

        
    if(strerrmsg!="")
    {
        alert(strerrmsg);
        return false;
    }
    else
    
    return true;
}
