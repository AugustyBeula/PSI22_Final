// JScript File
  var strService="PurchaseBillService";
  var Pagemasterctrl="IdeatecTransaction";
  var Pagecontentholder="ContentPlaceHolder1";  
  var Pagectrlstr=Pagemasterctrl +"_" + Pagecontentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var PagectrlBasestr=Pagemasterctrl +"_" + Pagecontentholder+"_"  ;
  var ctrlBasestrDollar=Pagemasterctrl +"$" + Pagecontentholder+"$" ;
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlstrgridbtn=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
  var gridother=masterctrl +"_" + contentholder+"_" + "FIFTHLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
  
//  var gridotherEx=masterctrl +"_" + contentholder+"_" + "SIXTHLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
  
  var txt_VNO;
  var txt_Date;
  var hid_pyear;
  var hidpb;
  var txt_Reference;
  var txt_Supplier;
  var txt_SupplierID;
  var txt_SuppRefNo;
  var txt_SuppDate;
  var txt_tax;
  var txt_Remarks;
  var gv_ID;
  var gvtax;
  var chkisvat;
  var grdOthercharge;
  var hidqtyoverridable;
  var gvtotal;
  var cbo_Type;
  var btnDCNO;
  var hid_Date;
  var usrctrlSupplier_id;
  var usrctrlSupplier_txtsearch;
  var hid_Date;
  var btnNew;
  var btnSearch; 
  var chk_Vat;
  var cbo_Tax;
  var ModeF=""; 
  var chkExcTax;
  var gvoex;
  var chkCapGoods;
  
  var chk_GST;
  var hidGSTApplicable;
  var pnlchkVat;
  var hidSupplierGST;
  var hidSupplierStateID;
  var grdHeading;
  var lblStatus;
  var hidSessionId;
  var HidGSTScheme;
         
function fnSupplierselected()
{    
    fnPageElements()
   
   // clearboxes();
       
    if (gv_ID!=null)
   {  
        if (gv_ID.rows.length > 1)
        { 
            
            txt_SupplierID.value = usrctrlSupplier_id.value
            postBackHiddenField(PagectrlBasestr+'supplierselected');                   
            
        }   
        else
        {
            txt_SupplierID.value = usrctrlSupplier_id.value
        }
    
   } 
        
        txt_SupplierID.value = usrctrlSupplier_id.value
        strparam = fnconcat("SupplierID" , OleDbTypeInteger  ,txt_SupplierID.value,0);   
        fnCallWS("SearchList",strparam,"GetSupplierGST","fnSupplierGST")
}

function fnSupplierGST(result)
        {
         var strerrmsg="";
         strmessage = "";  
         fnPageElements();
         var res = result;
         var det = res.split("^");
         hidSupplierStateID.value=det[0];
         hidSupplierGST.value = det[1];
         if (det[2] > 0) {
             HidGSTScheme.value = det[2]
         }

         if (det[2] != 4) {
             if (det[0] <= 0) {
                 if (fnCompareDt(txt_Date.value, hidGSTApplicable.value) != 2) {
                     strerrmsg += "Supplier State\n";
                 }
             }
             if (det[1] != 1) {
                 if (fnCompareDt(txt_Date.value, hidGSTApplicable.value) != 2) {
                     strerrmsg += "Supplier GST No\n";
                 }
             }
         }
               
            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                document.getElementById(PagectrlBasestr+"usrctrlSupplier_id").value = "";
                document.getElementById(PagectrlBasestr+"usrctrlSupplier_txtsearch").value= "";
                return false;
            }
           else
         return true;
         }


        function fnSupplierSearch(flag)
        {
            if(flag==1)
                window.open("../General/GN_SupplierPopup.aspx?pathflag=11"); 
            if(flag==2)
                window.open("../Masters/Supplier.aspx?popup=1&Suppliername="+document.getElementById(PagectrlBasestr+"usrctrlSupplier_txtsearch").value); 
            if(flag==3)
                window.open("../Masters/Item.aspx?popup=1"); 
        }
  
        function fnsupplierAssign(result)
        {
            var strsupplierid= result.split(":");
            txt_SupplierID=document.getElementById(PagectrlBasestr+"usrctrlSupplier_id");
            txt_Supplier=document.getElementById(PagectrlBasestr+"usrctrlSupplier_txtsearch");
            txt_SupplierID.value=strsupplierid[0];
            txt_Supplier.value=strsupplierid[1];
            fnSupplierselected();
        }
  
   function fnservice()
           {    
                return strService;
   }

            function fnPageElements()
                {    
               
                    txt_VNO=document.getElementById(PagectrlBasestr+"txtVNO");      
                    txt_Date=document.getElementById(PagectrlBasestr+"txtDate");
                    hid_pyear=document.getElementById(PagectrlBasestr+"hidpyear");
                    hidpb=document.getElementById(PagectrlBasestr+"hidpb");
                    txt_Reference=document.getElementById(PagectrlBasestr+"txtReference");
                    txt_Supplier=document.getElementById(PagectrlBasestr+"txtSupplier");
                    txt_SupplierID=document.getElementById(PagectrlBasestr+"hidsupplier");
                    txt_SuppRefNo=document.getElementById(PagectrlBasestr+"txtSuppRefNo");
                    txt_SuppDate=document.getElementById(PagectrlBasestr+"txtSuppDate");                    
                    txt_tax=document.getElementById(PagectrlBasestr+"cboTax");
                    txt_Remarks=document.getElementById(PagectrlBasestr+"txtRemarks");
                    gv_ID=document.getElementById(Pagectrlstr+"GV_IdeaGrid");
                    gvtax=document.getElementById(PagectrlBasestr+"gvtax");
                    chkisvat=document.getElementById(PagectrlBasestr+"chkIsVat");
                    chkExcTax= document.getElementById(PagectrlBasestr+"chkExcTax");
                    cbo_Othercharges=document.getElementById(PagectrlBasestr+"cboOthercharges");
                    txt_Amount=document.getElementById(PagectrlBasestr+"txtAmount");
                    grdOthercharge=document.getElementById(pageCtrlStroc+"GV_IdeaGrid");
                    btnOtherGridAdd=document.getElementById(PagectrlBasestr+"btnOtherGridAdd");
                    btnOtherGridUpdate=document.getElementById(PagectrlBasestr+"btnOtherGridUpdate");
                    btnOtherGridReset=document.getElementById(PagectrlBasestr+"btnOtherGridReset");
                    hidqtyoverridable=document.getElementById(PagectrlBasestr+"hidqtyoverridable");
                    gvtotal=document.getElementById(PagectrlBasestr+"gvtotal");
                    cbo_Type=document.getElementById(PagectrlBasestr+"cboType");
                    btnDCNO=document.getElementById(ctrlstrgridbtn+"btn_DCNO");
                    usrctrlSupplier_id=document.getElementById(PagectrlBasestr+"usrctrlSupplier_id");
                    usrctrlSupplier_txtsearch=document.getElementById(PagectrlBasestr+"usrctrlSupplier_txtsearch");
                    hid_Date=document.getElementById(PagectrlBasestr+"hidDate");
                    btnNew=document.getElementById(PagectrlBasestr+"btnnew");
                    btnSearch=document.getElementById(PagectrlBasestr+"btnSearch");
                    cbo_Tax=document.getElementById(PagectrlBasestr+"cboTax")
                    gvoex=document.getElementById(pageCtrlStrocE+"GV_IdeaGrid");
                    hidUomConvesion = document.getElementById(PagectrlBasestr + "hidUomConvesion");
                    chkCapGoods = document.getElementById(PagectrlBasestr + "chkCapGoods");
                   grdHeading= document.getElementById(PagectrlBasestr + "grdHeading");
                    
                    chk_GST = document.getElementById(PagectrlBasestr + "chkGST"); 
                    hidGSTApplicable =document.getElementById(PagectrlBasestr + "hidGSTApplicable"); 
                    pnlchkVat =document.getElementById(PagectrlBasestr + "pnlIsvat"); 
                    hidSupplierGST = document.getElementById(PagectrlBasestr + "hidSupplierGST"); 
                    hidSupplierStateID = document.getElementById(PagectrlBasestr + "hidSupplierStateID");
                    lblStatus = document.getElementById(PagectrlBasestr + "lblStatus");
                    hidSessionId = document.getElementById(PagectrlBasestr + "hidGID");
                    HidGSTScheme = document.getElementById(PagectrlBasestr + "HidGSTScheme");
              }


           function cbovatED()
           
                     {
                        chk_Vat= document.getElementById(PagectrlBasestr+"chkIsVat")
                        cbo_Tax=document.getElementById(PagectrlBasestr+"cboTax")
                        chkExcTax= document.getElementById(PagectrlBasestr+"chkExcTax")
                        
                         if(chk_Vat.checked==false)
                         {
                           cbo_Tax.disabled=false;
                             postBackHiddenField(PagectrlBasestr+"Hidvat_tax");
                              postBackHiddenField(PagectrlBasestr+"hidChkStatus");
                        
                         }
                  
                         else
                         {
                         cbo_Tax.disabled=true;
                         cbo_Tax.value="-1";
                          postBackHiddenField(PagectrlBasestr+"Hidvat_tax");
                           postBackHiddenField(PagectrlBasestr+"hidChkStatus");
                         }
                        
                    }
                    
             function chkStatus()
           
                     {
                        chkExcTax= document.getElementById(PagectrlBasestr+"Hidvat_tax")
                        
                         if(chkExcTax.checked==false)
                         { 
                             postBackHiddenField(PagectrlBasestr+"Hidvat_tax");
                         }
                         else
                         {
                          postBackHiddenField(PagectrlBasestr+"hid_ExecTax");
                         }
                    }
           
          function fnvalidate()
       
           { 
           
                    var strerrmsg="";
                    
                    fnPageElements();
                    
                    if(fnRestrictSplChars()==false)
                        return false;
                    
                    if(trimAll(txt_Date.value)=="") 
                        strerrmsg+="Date\n"; 
                        
                    if (fnCompareDt(txt_Date.value,hidGSTApplicable.value) == 2)
                     {
                       if (chk_GST.checked == true)
                          strerrmsg+="Purchase Bill Date should be Greater than or Equal to GSTApplicableDate (" + hidGSTApplicable.value + ")\n"; 
//                   strerrmsg+="Vat or Tax Only Applicable\n";  
                       else if (chkisvat.checked == false && trimAll(cbo_Tax.value)=="-1")  
                          strerrmsg+="Select Is Vat or Tax \n";                   
                    }    
                    else
                    {
                      if (chk_GST.checked == false)
                         {
                           strerrmsg+="Purchase Bill Date should be Less than to GSTApplicableDate (" + hidGSTApplicable.value + ")\n" ;
//               strerrmsg+="Select Is GST\n";
                          }
             
                       if ((hidSupplierGST.value != 1) && (trimAll(txt_SupplierID.value)!=""))
                       {
                           if (HidGSTScheme.value != "4") {
                               strerrmsg += "Supplier must have GST No or GST Exempted\n";
                           }
                          }
                    } 
                      
                         if(gv_ID==null)
                          strerrmsg+="Purchase Bill Item Details\n";
                         if (gv_ID!=null)
                         {  
                             if (gv_ID.rows.length<=1)
                              strerrmsg+="Purchase Bill Item Details\n";
                         } 
                    
                                    
                     if(trimAll(document.getElementById(PagectrlBasestr+"usrctrlSupplier_id").value)=="") 
                        strerrmsg+="Supplier Name\n"; 
                        
                     
                        if(trimAll(hid_Date.value)!="" && trimAll(txt_Date.value)!="" ) 
                if(fnCompareDt(txt_Date.value,hid_Date.value)==1)
                    strerrmsg+="Purchase Bill Date should be Less than or Equal to Current Date\n";
                else
                {
                    var strErrdt=fnChkFinDate(txt_Date.value,"DC Purchase Bill");
                    if(strErrdt!="1")
                        strerrmsg +=strErrdt;
                }    
                        
                     if(trimAll(txt_SuppRefNo.value)=="") 
                        strerrmsg+="Supplier Ref No\n"; 
                        
//                     if(trimAll(txt_SuppRefNo.value)!="") 
                     if(trimAll(txt_SuppDate.value)=="") 
                        strerrmsg+="Supplier Date\n"; 
                        
                     if(fnCompareDt(txt_SuppDate.value,txt_Date.value)==1) 
                      strerrmsg+=" Supplier Date cannot be greater than DCPurchase Date\n";   
                      
                     if(trimAll(txt_tax.value)=="-1" && chkisvat.checked==false && chk_GST.checked==false) 
                        strerrmsg+="Tax\n"; 
                     
                   var tc=txt_Remarks.value.length
                   if(trimAll(txt_Remarks.value)!="")
                   if(tc>1000) 
                        strerrmsg+="Remarks length with in 1000 Characters\n";
                                                        
                     
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                        return true;
     
          }
           function CallWebMethod(methodType)
            {
                 lblMsg=document.getElementById("lblmsg");
                 lblMsg.innerText ="";
                         
                 
                 fnPageElements();
                 
                                  
                 var strparam="";
                 
                  switch(methodType)
                      {
                          case "insert":
                           if((updateChecking()==true) && (updateOtherChargesChecking()==true))
                             {
                                ModeFlag=true;
                                ModeF=1;
                                var isvat=0;
                                var TaxExculde=0; 
                                if (chkisvat.checked == true)
                                    isvat = 1;
                                else
                                    isvat = 0;
                                    
                                if (chkExcTax.checked == true)
                                    TaxExculde = 1;
                                else
                                    TaxExculde = 0;
                                if (chkCapGoods.checked == true)
                                    var CapGoods = 1;
                                else
                                    var CapGoods = 0;
                                    
                                strparam = fnconcat("DCPurchaseBillID" , OleDbTypeBigInt  ,0,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hid_pyear.value,1);
                                strparam += fnconcat("No" , OleDbTypeInteger  , 0,1);
                                strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger , txt_SupplierID.value,1);
                                strparam += fnconcat("SupplierInvoiceNo" , OleDbTypeVarChar , txt_SuppRefNo.value,1);
                                strparam += fnconcat("SupplierInvoiceDate" , OleDbTypeDBDate , txt_SuppDate.value,1);
                                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric ,"totqty",1);
                                strparam += fnconcat("TotalAmount" , OleDbTypeCurrency ,"totamt",1);
                                strparam += fnconcat("TotalTaxAmount" , OleDbTypeCurrency ,"tottaxamt",1);
                                strparam += fnconcat("TotalOtherAmount" , OleDbTypeCurrency ,"tototheramt",1);
                                strparam += fnconcat("GrandTotalAmount" , OleDbTypeCurrency ,"totgrandamt",1);                                
                                strparam += fnconcat("IsVat" , OleDbTypeInteger  ,isvat,1); 
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks.value),1);
                                //strparam += fnconcat("FAVoucherID" , OleDbTypeInteger  ,0,1);                                
                                strparam += fnconcat("Type" , OleDbTypeInteger  , cbo_Type.value,1);
                                if (chkisvat.checked == true || chk_GST.checked == true) 
                                    strparam += fnconcat("TaxID" , OleDbTypeInteger  , "",1);
                                else
                                    strparam += fnconcat("TaxID" , OleDbTypeInteger  , cbo_Tax.value,1);
                                    
                                strparam += fnconcat("TaxExtra" , OleDbTypeInteger  ,TaxExculde,1);
                                strparam += fnconcat("IsGst" , OleDbTypeBoolean  , chk_GST.checked,1); 
                                strparam += fnconcat("CreatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                                strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger  ,"empid",1);
                                strparam += fnconcat("UpdatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                                strparam += fnconcat("Updated_ExecutiveID", OleDbTypeInteger, "empid", 1);
                                strparam += fnconcat("Category_Id", OleDbTypeInteger, 1, 1);
                                strparam += fnconcat("IsCapitalgoods", OleDbTypeTinyInt, CapGoods, 1);
                                return strparam + "^" + hidqtyoverridable.value + "^" + hidUomConvesion.value + "^" + hidSessionId.value;
                               break;
                           }
                               else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }   
                              
                        case "update":
                         if((updateChecking()==true) && (updateOtherChargesChecking()==true))
                             {
                                ModeFlag=true;
                                ModeF=1;
                                if (chkisvat.checked == true)
                                    isvat = 1;
                                else
                                    isvat = 0;
                                if (chkExcTax.checked == true)
                                    TaxExculde = 1;
                                else
                                    TaxExculde = 0;
                                if (chkCapGoods.checked == true)
                                    var CapGoods = 1;
                                else
                                    var CapGoods = 0;
                                    
                                strparam = fnconcat("DCPurchaseBillID" , OleDbTypeBigInt  ,hidpb.value,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hid_pyear.value,1);
                                strparam += fnconcat("No" , OleDbTypeInteger  , 0,1);
                                strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger , txt_SupplierID.value,1);
                                strparam += fnconcat("SupplierInvoiceNo" , OleDbTypeVarChar , txt_SuppRefNo.value,1);
                                strparam += fnconcat("SupplierInvoiceDate" , OleDbTypeDBDate , txt_SuppDate.value,1);
                                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric ,"totqty",1);
                                strparam += fnconcat("TotalAmount" , OleDbTypeCurrency ,"totamt",1);
                                strparam += fnconcat("TotalTaxAmount" , OleDbTypeCurrency ,"tottaxamt",1);
                                strparam += fnconcat("TotalOtherAmount" , OleDbTypeCurrency ,"tototheramt",1);
                                strparam += fnconcat("GrandTotalAmount" , OleDbTypeCurrency ,"totgrandamt",1);                                
                                strparam += fnconcat("IsVat" , OleDbTypeInteger  ,isvat,1); 
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks.value),1);
                                //strparam += fnconcat("FAVoucherID" , OleDbTypeInteger  ,0,1);                                
                                strparam += fnconcat("Type" , OleDbTypeInteger  , cbo_Type.value,1);
                                if (chkisvat.checked == true || chk_GST.checked == true)
                                    strparam += fnconcat("TaxID" , OleDbTypeInteger  , "",1);
                                else
                                    strparam += fnconcat("TaxID" , OleDbTypeInteger  , cbo_Tax.value,1); 
                                strparam += fnconcat("TaxExtra" , OleDbTypeInteger  ,TaxExculde,1);
                                strparam += fnconcat("IsGst" , OleDbTypeBoolean  , chk_GST.checked,1);        
                                strparam += fnconcat("CreatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                                strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger  ,"empid",1);
                                strparam += fnconcat("UpdatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                                strparam += fnconcat("Updated_ExecutiveID", OleDbTypeInteger, "empid", 1);
                                strparam += fnconcat("Category_Id", OleDbTypeInteger, 1, 1);
                                strparam += fnconcat("IsCapitalgoods", OleDbTypeTinyInt, CapGoods, 1);
                                return strparam + "^" + hidqtyoverridable.value + "^" + txt_VNO.value + "^" + hidUomConvesion.value + "^" + hidSessionId.value;
                                break;
                               }
                               else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }   
                        case "delete":
                              ModeFlag=true;
                              ModeF=1;
                               strparam = fnconcat("DCPurchaseBillID" , OleDbTypeBigInt  ,hidpb.value,0);
                               return strparam + "^" + txt_VNO.value + "^" + hidSessionId.value;
                               break;
                            //                       

                      case "clear":
                          return hidSessionId.value;

                          case "Search":
                                                                 
                                    return "../Search/Search2005.aspx?tgnm=sr_DCPurchaseBill";
                                break;  
                            
                               
                            case "Report":
                                 window.open("../Reports/RP_PurchaseBillReg.aspx");
                                  
                                break;
                             
                        case "print":
                               if (chk_GST.checked == true) {
                                    hidpb = document.getElementById(PagectrlBasestr + "hidpb");
                                    window.open("../Reports/RP_PurchaseBill.aspx?DcPurchaseBillID=" + hidpb.value + "&isGST=1");
                                }
                                else {
                                    hidpb = document.getElementById(PagectrlBasestr + "hidpb");
                                    window.open("../Reports/RP_PurchaseBill.aspx?DcPurchaseBillID=" + hidpb.value + "&isGST=0");
                                 }
                               break;
                      }
        
            }
            
              function updateChecking()
            {
              fnGetGridElements();
              if(trimAll(txtItem.value)=="")
              return true;
              else
              return false;
            }

             function updateOtherChargesChecking()
             {
             txt_Amount=document.getElementById(gridother+"txt_Amount");  
             if(trimAll(txt_Amount.value)=="")
              return true;
              else
              return false;
            }
      
            
            
        function fnInsert(result)
             { 
 
              var lblMsg=document.getElementById("lblmsg");
              var divaadd=document.getElementById("divadd");
              var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
              if(result== -1  ||  result==-100)
              {
                  divadd.style.display ="table-cell";
                  if(result!="-1")
                  fnDisErr("Purchase Bill : "+result, 1, "Insertion", "Inserted" ,lblMsg );
                  else
                  fnDisErr("Purchase Bill ",result, "Insertion", "Inserted" ,lblMsg );
              }
              else
              {
                  if(result.indexOf(":")!="-1")
                  {
                           var dcid = new Array();
                            dcid= result.split(":");
                            
                        if(fnIsValidNumber(dcid[1])==true)
                          {
                          txt_VNO=document.getElementById(PagectrlBasestr+"txtVNO");   
                          txt_VNO.value = dcid[1]
                          hidpb=document.getElementById(PagectrlBasestr+"hidpb");
                          hidpb.value =  dcid[0];
                          lblMsg.innerHTML ="<b>New Purchase Bill :"+ dcid[1]+ " </b>  Successfully Saved."
                          fnclear();
                          fnAddctrlSetting();
                          }
                          else
                          {
                          divadd.style.display ="table-cell";
                          lblMsg.innerText=result;
                          }
                  }
                 else
                 {
                    divadd.style.display ="table-cell";
                    lblMsg.innerText=result;
                 }
              }
             

           }
              

        function fnUpdate(result)
          {
              lblMsg=document.getElementById("lblmsg");
              var divamod=document.getElementById("divmod");
              var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
              if(result== -1  ||  result==-100)
              {
               divamod.style.display="table-cell";
               fnDisErr("Purchase Bill", result, "Updation", "Updated",lblMsg  );
               fnusrctrl_moddelBlock();
               }
               else
               {
                    if(result=="1")
                    {
                        fnDisErr("Purchase bill", result, "Updation", "Updated",lblMsg  );
                        fnctrlSetting();
                    }
                    else
                    {
                        divamod.style.display="table-cell";
                        lblMsg.innerText=result;
                    }
              }
            
          }


        function fnDelete(result)
        {
            var lblMsg=document.getElementById("lblmsg");
            if(!isNaN(result))
            fnDelDisErr("Purchase Bill", result, "Deletion", "Deleted",lblMsg);
            else
            fnDelErr("Purchase Bill",lblMsg);
        }

         function fnclear()
           {   
             
                    fnPageElements();
//                    btnDCNO.style.display="none";


                    if(ModeFlag==true) 
                    {
                    usrctrlSupplier_id=document.getElementById(PagectrlBasestr+"usrctrlSupplier_id");
                    usrctrlSupplier_txtsearch=document.getElementById(PagectrlBasestr+"usrctrlSupplier_txtsearch");
                    usrctrlSupplier_txtsearch.disabled=true;
                    document.getElementById(PagectrlBasestr+"usrctrlSupplier_lstitems").disabled=false;
                    usrctrlSupplier_id.disabled = true;
                    btnSearch.style.display="none";
                   // btnNew.style.display="none";
                    txt_tax.disabled=true;
                    chk_GST .disabled = true;
                    chkisvat.disabled=true;
                    chkisvat.checked=false;
                    chkExcTax.disabled=true;
                    chkExcTax.checked=false; 
                    txt_tax.value="-1";
//                    hidpb.value="0";
                    txt_Remarks.value = "";
                    chkCapGoods.checked = false;
                    
                    //gridotherEx
                    
                    if (grdOthercharge!= null)
                    {
                        for(i=0;i<grdOthercharge.rows.length;i++)
                        {
                        grdOthercharge.rows[i].cells[grdOthercharge.rows[i].cells.length-1].style.display="none";
                        grdOthercharge.rows[i].cells[grdOthercharge.rows[i].cells.length-2].style.display="none";
                        }
                    grdOthercharge.disabled=true;
                    }
                    
                    if (gvoex!= null)
                    {
                        for(i=0;i<gvoex.rows.length;i++)
                        {
                        gvoex.rows[i].cells[gvoex.rows[i].cells.length-1].style.display="none";
                        gvoex.rows[i].cells[gvoex.rows[i].cells.length-2].style.display="none";
                        }
                    gvoex.disabled=true;
                    }
                    
                   }
                    
              if(ModeF=="")
                 {
                 
                    txt_tax.disabled=true;
                    chkisvat.disabled=false;
                    chk_GST.disabled=false;
                    chk_GST.checked=true;
                     chkExcTax.disabled=false;
                     chkExcTax.checked=false;
                    txt_Reference.value="";
                    txt_SuppRefNo.value="";
                    txt_VNO.value="";
                    cbo_Type.disabled=false;
                    cbo_Type.value = "1";
                    HidGSTScheme.value = "0";
                    document.getElementById(PagectrlBasestr+"usrctrlSupplier_lstitems").disabled=false;
                    usrctrlSupplier_txtsearch=document.getElementById(PagectrlBasestr+"usrctrlSupplier_txtsearch");
                    usrctrlSupplier_txtsearch.value="";
                    usrctrlSupplier_txtsearch.disabled=false;
                    usrctrlSupplier_id.disabled=false;
                    chkisvat.checked=true;
                    usrctrlSupplier_id=document.getElementById(PagectrlBasestr+"usrctrlSupplier_id");
                    usrctrlSupplier_id.value="";
                    document.getElementById(PagectrlBasestr+"usrctrlSupplier_txtsearch").disabled=false;
                    document.getElementById(PagectrlBasestr+"usrctrlSupplier_id").disabled=false;
                    btnSearch.style.display="table-cell";
                //    btnNew.style.display="table-cell";
                    txt_tax.value="-1"; //shan
                    postBackHiddenField(PagectrlBasestr + 'formreset');
                    chkCapGoods.checked = false;
 
                }
              //   }   
                  ModeF="";
                    
                    
                    
                    
                  if(ModeFlag==false)
                   {
                        txt_VNO.value="";
                        txt_Date.value=hid_Date.value;
                        document.getElementById(PagectrlBasestr+"usrctrlSupplier_lstitems").disabled=false;
                        txt_Reference.value="";
                        txt_SuppRefNo.value="";
                        txt_SuppDate.value="";                   
                        txt_Remarks.value="";
                        txt_tax.value="-1";
                        cbo_Type.disabled=false;
                        cbo_Type.value="1";
                        hidpb.value="0";
                        txt_SupplierID.value =""
                        usrctrlSupplier_id.value = ""
                        usrctrlSupplier_txtsearch.value =""
                        usrctrlSupplier_txtsearch.disabled = false
                     //   btnNew.style.display="table-cell";
                        btnSearch.style.display="table-cell";
                        // bolformreset = true;
                        chkCapGoods.checked = false;
                        lblStatus.innerText = "";
                        HidGSTScheme.value = "0";
                        postBackHiddenField(PagectrlBasestr+'formreset');
                   }      
                   
                 var  GridBtnAdd =document.getElementById( Pagectrlstr + "GridView_btnAdd");
                 if(GridBtnAdd!=null)
                 GridBtnAdd.style.display="none";
                 
                 var GridBtnUpdate =document.getElementById( Pagectrlstr + "GridView_btnUpdate");
                 if(GridBtnUpdate!=null)
                 GridBtnUpdate.style.display="none";
                 
                var GridBtnClear=document.getElementById( Pagectrlstr + "btnClear");
                 if(GridBtnClear!=null)
                 GridBtnClear.style.display="none";
                 
//                 var  GrdEBtnAdd =document.getElementById( gridotherEx + "GridView_btnAdd");
//                 if(GridBtnAdd!=null)
//                 GridBtnAdd.style.display="none";
//                 
//                 var GrdEBtnUpdate =document.getElementById( gridotherEx + "GridView_btnUpdate");
//                 if(GridBtnUpdate!=null)
//                 GridBtnUpdate.style.display="none";
//                 
//                var GrdEBtnClear=document.getElementById( gridotherEx + "btnClear");
//                 if(GridBtnClear!=null)
//                 GridBtnClear.style.display="none";
                  
                   
                 if (gv_ID!=null)
                 {  
                  for(i=0;i<gv_ID.rows.length;i++)
                   {
                   gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
                   gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
                    }
                      gv_ID.disabled=true;
                }
                
                
           
                 if (grdOthercharge!=null)
                 {  
                  for(i=0;i<grdOthercharge.rows.length;i++)
                   {
                   grdOthercharge.rows[i].cells[grdOthercharge.rows[i].cells.length-1].style.display="none";
                   grdOthercharge.rows[i].cells[grdOthercharge.rows[i].cells.length-2].style.display="none";
                    }
                      grdOthercharge.disabled=true;
                }
                
                   
                   
                    
                 var  GridOtherBtnAdd =document.getElementById( pageCtrlStroc + "GridView_btnAdd");
                 if(GridOtherBtnAdd!=null)
                 GridOtherBtnAdd.style.display="none";
          
                 
                 var GridOtherBtnUpdate =document.getElementById( pageCtrlStroc + "GridView_btnUpdate");
                 if(GridOtherBtnUpdate!=null)
                 GridOtherBtnUpdate.style.display="none";
                        
                   var GridOtherBtnClear=document.getElementById( pageCtrlStroc + "btnClear");
                 if(GridBtnClear!=null)
                  GridOtherBtnClear.style.display="none";
                  
                  
                  
                 var  GridExBtnAdd =document.getElementById( pageCtrlStrocE + "GridView_btnAdd");
                 if(GridExBtnAdd!=null)
                 GridExBtnAdd.style.display="none";
                 
                 var GridExBtnUpdate =document.getElementById( pageCtrlStrocE + "GridView_btnUpdate");
                 if(GridExBtnUpdate!=null)
                 GridExBtnUpdate.style.display="none";
                        
                   var GridExBtnClear=document.getElementById( pageCtrlStrocE + "btnClear");
                 if(GridExBtnClear!=null)
                  GridExBtnClear.style.display="none";
               
                
                
                
//                var GridBtnAdd =document.getElementById( Pagectrlstr + "GridView_btnAdd");
//                 GridBtnAdd.style.display="none";
//                var GridBtnClear=document.getElementById( Pagectrlstr + "btnClear");
//                 GridBtnClear.style.display="none";
                
                
                 
                 
                   var  GridBtnAdd =document.getElementById( Gridctrlstrloc + "GridView_btnAdd");
                 if(GridBtnAdd!=null)
                 GridBtnAdd.style.display="none";
                 
                 var GridBtnUpdate =document.getElementById( Gridctrlstrloc + "GridView_btnUpdate");
                 if(GridBtnUpdate!=null)
                 GridBtnUpdate.style.display="none";
                 
                var GridBtnClear=document.getElementById( Gridctrlstrloc + "btnClear");
                 if(GridBtnClear!=null)
                 GridBtnClear.style.display="none";
                 
                 
                 
                if(gvtax!=null)
                     gvtax.disabled = true;
                     
                     
                    if (btnOtherGridUpdate!=null)
                    btnOtherGridUpdate.disabled = true;
                            
                                     
           
                  //  chkisvat.style.display="none";
                    
                    if (gvtotal!=null)
                    gvtotal.disabled=true;
                    
                    txt_tax.disabled=true;
                
                    fnusctrl_Clear();
                  var si_mode=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode");      
                  si_mode="0";
                  
                    if( ModeF!=1)
                    {
                         
                    }
                  
             }

   
                  
                
         
                
                 
                 
            function fnGeneral()
             {
                         
                fnPageElements(); 

            }     
            
function fn_ChkGST()
    {
      fnPageElements();
    
   var chk_Vat= document.getElementById(PagectrlBasestr+"chkIsVat");
   var cbo_Tax=document.getElementById(PagectrlBasestr+"cboTax");
   
   if (chk_GST.checked == true)
      {
        chk_Vat.disabled=true;
        cbo_Tax.disabled = true;
        chk_Vat.checked=false; 
        cbo_Tax.value="-1";        
      }
   else
   {
     chk_Vat.disabled=false;
     cbo_Tax.disabled = true;
     chk_Vat.checked=true; 
    cbo_Tax.value="-1"; 
     //pnlchkVat.style.display = "table-cell"; 
   }   
  postBackHiddenField(PagectrlBasestr+"Hidvat_tax");
  //postBackHiddenField(PagectrlBasestr+"hidChkStatus");
 }    