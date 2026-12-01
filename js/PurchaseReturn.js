// JScript File

  var strService="PurchaseReturnService";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  //var ctrlstr= "THIRDLEVEL" +"_";
 // var ctrlstr=masterctrl +"_" + contentholder+"_" + "SECONDLEVEL" +"_";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
  var gridother=masterctrl +"_" + contentholder+"_" + "FIFTHLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
  var ctrlstrgridbtn=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
  var txt_VONumber;
  var txt_Date;
  var hid_pyear;
  var hid_pr;
   var hid_SupplierID;
  var txt_Reference;
  var cbo_StockPoint;
  var txt_Supplier;
  var hid_SupplierID;
  var txt_DueDate;
  var txt_PaymentTerms;
  var txt_Others;
  var txt_DeliveryTerms;
  var txt_TermsConditions;
  var txt_Remarks;
  var cbo_Against;
  var txtuom;
  var txtuomid;
  var lblMsg;
  var gv_ID;
  var Hid_GridChangeIndex;
  var cbo_Othercharges;
  var txt_Amount;
  var cbo_Against;
  var cbo_Tax;
  var chk_Vat;
  var hid_ChangeIndex;
  var btn_OtherGridAdd;
  var btn_OtherGridReset;
  var Hid_against;
  var hid_Date;
  var hidqtyoverridable;
  var hid_StockPoint;
  var txt_Supplierid;
  var gvoc;
  var ModeF="";
  var btnSearch;
  var gvtotal;
  var gvtax;
  var btnOtherGridUpdate;
  var btnOtherGridReset;
  var btn_Item;
  var btnNew;
  var hidMultiUomController;
  var cboType;
  var chk_GST;
  var hidSupplierStateID;
  var hidSupplierGST;
  var cboGSTScheme;
  var lblStatus;
  
    function fnservice()
           {    
                return strService;
           }
            function fnElements()
                {   
               
                    txt_VONumber=document.getElementById(pageCtrlBaseStr+"txtVNO");      
                    txt_Date=document.getElementById(pageCtrlBaseStr+"txtDate");
                    hid_pyear=document.getElementById(pageCtrlBaseStr+"hidpyear");
                    txt_Reference=document.getElementById(pageCtrlBaseStr+"txtReference");
                    
                    txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
                    txt_Supplierid=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
                    
                    hid_SupplierID=document.getElementById(pageCtrlBaseStr+"hidSupplierID");
                    hidMultiUomController=document.getElementById(pageCtrlBaseStr+"hidMultiUomController");
                    cbo_StockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
                    cbo_Against=document.getElementById(pageCtrlBaseStr+"cboAgainst"); 
                    txt_Remarks=document.getElementById(pageCtrlBaseStr+"txtRemarks");
                    hid_SupplierID=document.getElementById(pageCtrlBaseStr+"hidSupplierID");
                    gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                    hid_pr = document.getElementById(pageCtrlBaseStr + "hidpr");
                //    hid_pr = document.getElementById(pageCtrlBaseStr + "HidSTkClear");
                    
                    Hid_GridChangeIndex=document.getElementById(pageCtrlBaseStr+"HidGridChangeIndex");
                    cbo_Othercharges=document.getElementById(pageCtrlBaseStr+"cboOthercharges");
                    txt_Amount=document.getElementById(pageCtrlBaseStr+"txtAmount");
                    cbo_Against=document.getElementById(pageCtrlBaseStr+"cboAgainst"); 
                    cbo_Tax=document.getElementById(pageCtrlBaseStr+"cboTax");
                    chk_Vat=document.getElementById(pageCtrlBaseStr+"chkVat");
           
                    hid_ChangeIndex=document.getElementById(pageCtrlBaseStr+"Hid_ChangeIndex");
                  //  btn_OtherGridAdd=document.getElementById(pageCtrlBaseStr+"btnOtherGridAdd");
                   // btn_OtherGridReset=document.getElementById(pageCtrlBaseStr+"btnOtherGridReset");
                    btn_Item=document.getElementById(ctrlstrgridbtn+"btn_PONO");
                    Hid_against=document.getElementById(pageCtrlBaseStr+"Hid_against");
                    gv_OtherID=document.getElementById(pageCtrlBaseStr+"grdOthercharge");
                    Grd_VatTax=document.getElementById(pageCtrlBaseStr+"GrdVatTax");
                    hid_Date=document.getElementById(pageCtrlBaseStr+"hidDate");
                    hidqtyoverridable=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"hid_Qty");
                    hid_StockPoint=document.getElementById(pageCtrlBaseStr+"hidStockPoint");
                    gvoc=document.getElementById(pageCtrlStroc +"GV_IdeaGrid");
                    btnSearch=document.getElementById(pageCtrlBaseStr+"btnSearch");
                //    btnNew=document.getElementById(pageCtrlBaseStr+"btnnew");
                    gvtotal=document.getElementById(pageCtrlBaseStr+"gvtotal");
                    gvtax=document.getElementById(pageCtrlBaseStr+"gvtax");
                  //  btn_Item=document.getElementById(ctrlstrgridbtn+"btn_Item");
                    btnOtherGridUpdate=document.getElementById(pageCtrlBaseStr+"btnOtherGridUpdate");
                    btnOtherGridReset=document.getElementById(pageCtrlBaseStr+"btnOtherGridReset");
                    cboType=document.getElementById(pageCtrlBaseStr+"cboType");
                    chk_GST = document.getElementById(pageCtrlBaseStr + "chkGST"); 
                    hidSupplierStateID =document.getElementById(pageCtrlBaseStr + "hidSupplierStateID"); 
                    hidSupplierGST = document.getElementById(pageCtrlBaseStr + "hidSupplierGST");
                    cboGSTScheme = document.getElementById(pageCtrlBaseStr + "cboGSTScheme");
                    hidGSTApplicableDate = document.getElementById(pageCtrlBaseStr + "hidGSTApplicableDate");
                    lblStatus = document.getElementById(pageCtrlBaseStr + "lblStatus");
                    hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
            //   alert(Hid_GridChangeIndex.value);
                }
                
                
                
                  function fnothergrid()
                 {
                   
                 
                    var strerrmsg="";
                   
                    fnElements()
              
                   
         
                       if(cbo_Othercharges.value=="-1")
                            strerrmsg+="OtherCharges \n";
       
                           if((txt_Amount.value)=="")
                        strerrmsg+="Amount \n";
                        
                        
                      if(trimAll(strerrmsg)=="")
                         {
                              
                              txt_Amount.value=custRound(txt_Amount.value,RatePrecision);
                         }
                         
            
                        if(strerrmsg!="")
                       {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                        else
                        return true;
                }

                
                
                
          function fnvalidate()
          { 
        
              var strerrmsg="";
                if(fnRestrictSplChars()==false)
              return false;
              fnElements();
                     if(trimAll(txt_Supplier.value)=="") 
                        strerrmsg+="Supplier Name\n"; 
                        
                        
                    if(trimAll(txt_Supplier.value)!="")      
                    if(trimAll(txt_Supplierid.value)=="") 
                       strerrmsg+="Supplier \n";   
                     
                    if(cboGSTScheme.value=="0")
                   strerrmsg+="GST Scheme \n";    
                        
                     if(trimAll(txt_Date.value)=="") 
                        strerrmsg+="Date\n";
                      if(trimAll(cbo_StockPoint.value)=="-1") 
                      strerrmsg+="Stock Point\n";
                      
                      
                      if(trimAll(cbo_Against.value)=="") 
                      strerrmsg+="Against\n";
                      
                       if(trimAll(cboType.value)=="-1") 
                      strerrmsg+="Type\n";
                      
                      if (fnCompareDt(txt_Date .value,hidGSTApplicableDate.value) == 2)
             {
               if (chk_GST.checked == true)
               strerrmsg+="Purchase Return Date should be Greater than or Equal to GSTApplicableDate (" + hidGSTApplicableDate.value + ")\n"; 
//                   strerrmsg+="Vat or Tax Only Applicable\n";  
               else if (chk_Vat.checked == false && trimAll(cbo_Tax.value)=="-1")  
                  strerrmsg+="Select Is Vat or Tax \n";                   
             }    
             else
             {
             if (chk_GST.checked == false)
             {
             strerrmsg+="Purchase Return Date should be Less than to GSTApplicableDate (" + hidGSTApplicableDate.value + ")\n" ;
//               strerrmsg+="Select Is GST\n";
             }
             
//             if ((hidSupplierGST.value != 1) && (trimAll(txt_Supplierid.value)!=""))
//             {
//              strerrmsg+="Supplier must have GST No or GST Exempted\n"; 
//             }
             if ((hidSupplierGST.value != 1) && (trimAll(txt_Supplierid.value)!=""))
             {
             if(cboGSTScheme.value != "4")
             {
              strerrmsg+="Supplier must have GST No or GST Exempted\n"; 
              }
             }
             } 
                        
                    if(trimAll(hid_Date.value)!="" && trimAll(txt_Date.value)!="" ) 
                    if(fnCompareDt(txt_Date.value,hid_Date.value)==1)
                    strerrmsg+="Purchase return Date should be Less than or Equal to Current Date\n";
                    else
                    {
                    var strErrdt=fnChkFinDate(txt_Date.value,"Purchase Return");
                    if(strErrdt!="1")
                    strerrmsg +=strErrdt;
                    }
                        
                        
                        
                       if(gv_ID.rows.length<=1 || gv_ID==null )
                          strerrmsg+="Item Details \n";
                      

                      var tr= txt_Remarks.value.length
                      if(tr>1000) 
                        strerrmsg+="Remarks length with in 1000 Characters";
                     
                                          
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
                
                 var stractive=true;
                 var strinactive=false;
                 
                 fnElements();
                 
                                  
                 var strparam="";
                 
                  switch(methodType)
                      {
                          case "insert":
                          
                          //  if(updateChecking()==true)
                          
                            if((updateChecking()==true) && (updateOtherChargesChecking()==true))
                               { 
                                ModeF=1;
                                ModeFlag=true;
                                strparam = fnconcat("PurchaseReturnID" , OleDbTypeInteger,0,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                               
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hid_pyear.value,1);
                             
                                strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                              
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);  
                        
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger , txt_Supplierid.value,1);
                           
                                strparam += fnconcat("SupplierInvoiceNo", OleDbTypeInteger,1,1); 
                            
                                strparam += fnconcat("SupplierInvoiceDate",OleDbTypeDBDate,txt_Date.value,1); 
                                strparam += fnconcat("Against",OleDbTypeInteger,cbo_Against.value,1);
                                strparam += fnconcat("Type",OleDbTypeInteger,cboType.value,1); 
                                strparam += fnconcat("IsVat",OleDbTypeBoolean,chk_Vat.checked,1); 
                                
                                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric ,"totqty",1);
                            
                         
                                strparam += fnconcat("TotalAmount" , OleDbTypeNumeric ,"totamt",1);
                        
                                strparam += fnconcat("TotalTaxAmount",OleDbTypeNumeric,"tottaxamt",1);
                         
                                strparam += fnconcat("TotalOtherAmount",OleDbTypeNumeric,"tototheramt",1); 
                       
                                strparam += fnconcat("GrandTotalAmount",OleDbTypeNumeric,"grand",1);
                                strparam += fnconcat("StockPointID" , OleDbTypeNumeric, cbo_StockPoint.value,1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar,fnNewLineChar(txt_Remarks.value),1);
                                //strparam += fnconcat("FAVoucherID" , OleDbTypeNumeric,1,1);
                                
                                if(chk_Vat.checked==true)
                                    strparam += fnconcat("TaxID",OleDbTypeInteger,"",1);
                                else
                                    strparam += fnconcat("TaxID",OleDbTypeInteger,cbo_Tax.value,1); 

                                strparam += fnconcat("Created_ExecutiveID" , OleDbTypeNumeric,"EID",1);
                                strparam += fnconcat("IsGST" , OleDbTypeBoolean,chk_GST.checked,1);
                                strparam += fnconcat("GSTScheme" , OleDbTypeInteger  , cboGSTScheme.value,0);
                                return strparam + "^" + hidqtyoverridable.value + "^" + hidMultiUomController.value + "^" + hidSessionId.value;
                                break;
                               }
                               else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }   
                         
                              
                        case "update":
                       //  if(updateChecking()==true)
                            if((updateChecking()==true) && (updateOtherChargesChecking()==true))
                             {
                                 ModeF=1;
                                ModeFlag=true;
                                strparam = fnconcat("PurchaseReturnID" , OleDbTypeInteger  ,hid_pr.value,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                               
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hid_pyear.value,1);
                             
                                strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                              
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);  
                        
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger , txt_Supplierid.value,1);
                           
                                strparam += fnconcat("SupplierInvoiceNo", OleDbTypeInteger,1,1); 
                            
                                strparam += fnconcat("SupplierInvoiceDate",OleDbTypeDBDate,txt_Date.value,1); 
                                strparam += fnconcat("Against",OleDbTypeInteger,cbo_Against.value,1);
                                strparam += fnconcat("Type",OleDbTypeInteger,cboType.value,1); 
                                strparam += fnconcat("IsVat",OleDbTypeBoolean,chk_Vat.checked,1);  
                                
                                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric ,"totqty",1);
                                //"totqty"
                         
                                strparam += fnconcat("TotalAmount" , OleDbTypeNumeric ,"totamt",1);
                                //"totamt" 
                                strparam += fnconcat("TotalTaxAmount",OleDbTypeNumeric,"tottaxamt",1);
                                //"tottaxamt"
                                strparam += fnconcat("TotalOtherAmount",OleDbTypeNumeric,"tototheramt",1); 
                                //"tottaxamt"
                                strparam += fnconcat("GrandTotalAmount",OleDbTypeNumeric,"grand",1);
                                //"grandtotamt"
                                strparam += fnconcat("StockPointID" , OleDbTypeNumeric, cbo_StockPoint.value,1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar,fnNewLineChar(txt_Remarks.value),1);
                                //strparam += fnconcat("FAVoucherID" , OleDbTypeNumeric,1,1);
                                
                                if(chk_Vat.checked==true)
                                    strparam += fnconcat("TaxID",OleDbTypeInteger,"",1);
                                else
                                    strparam += fnconcat("TaxID",OleDbTypeInteger,cbo_Tax.value,1); 

                               strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeNumeric,"EID",1);
                               strparam += fnconcat("IsGST" , OleDbTypeBoolean,chk_GST.checked,1);
                               strparam += fnconcat("GSTScheme" , OleDbTypeInteger  , cboGSTScheme.value,0);
                              //strparam += fnconcat("Created_ExecutiveID", OleDbTypeNumeric,"EID",0);
                               return strparam + "^" + hidqtyoverridable.value + "#" + hid_StockPoint.value + "^" + txt_VONumber.value + "^" + hidMultiUomController.value + "^" + hidSessionId.value;
                             break;
                              }
                               else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }   
                         
                        case "delete":
                               ModeF=1;
                               ModeFlag=true;
                               strparam = fnconcat("PurchaseReturnID" , OleDbTypeInteger  ,hid_pr.value,0);
                               return strparam + "^" + txt_VONumber.value + "^" + hidSessionId.value;
                               break;

                      case "clear":
                          strparam = hidSessionId.value;
                          return strparam;
                          break;
                              
                          case "Search":
                                  return "../Search/Search2005.aspx?tgnm=sr_PurchaseReturn";
                               break;
                         case "Report":
                                 window.open("../Reports/RP_PurchaseReturnReg.aspx");
                                break;
                             
                        case "print":
                              hid_po=document.getElementById(pageCtrlBaseStr+"hidpr");
                              
                       if (chk_GST.checked == true) {
                             window.open("../Reports/RP_PurchaseReturn.aspx?PurReturnID="+hid_pr.value+"&isgst=1");
                             }
                            else {
                             window.open("../Reports/RP_PurchaseReturn.aspx?PurReturnID="+hid_pr.value+"&isgst=0");
                              }
                               break;
                      }
        
            }
            
            
            function fnGeneral()
            {
            
            }
            
              function updateChecking()
            {
              fnGetGridElements();
              if(trimAll(txtItemId.value)=="")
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
            if(result== -1  || result==-100)
            {
                divadd.style.display ="block";
                if(result!="-1")
                fnDisErr("Purchase Return:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                else
                fnDisErr("Purchase Return",result, "Insertion", "Inserted" ,lblMsg );
            }
            else
            {
                if(result.indexOf(":")!="-1")
                {
                    var ponoid= result.split(":");
                    if(fnIsValidNumber(ponoid[1])==true)
                    {
                        txt_VONumber=document.getElementById(pageCtrlBaseStr+"txtVNO");   
                        txt_VONumber.value = ponoid[1];
                        hid_po=document.getElementById(pageCtrlBaseStr+"hidpr");
                        hid_po.value =  ponoid[0];
                        lblMsg.innerHTML ="<b>New  Purchase Return :"+ ponoid[1]+ " </b>  Successfully Saved."
                        fnclear();
                        fnAddctrlSetting();
                    }
                    else
                    {
                        divadd.style.display ="block";
                        lblMsg.innerText=result;
                    }
                }
                else
                {
                    divadd.style.display ="block";
                    lblMsg.innerText= result;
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
                divamod.style.display="block";
                fnDisErr("Purchase Return", result, "Updation", "Updated",lblMsg  );
                fnusrctrl_moddelBlock();
            }
            else
            {
                if(result=="1")
                {
                    fnDisErr("Purchase Return", result, "Updation", "Updated",lblMsg  );
                    fnctrlSetting();
                }
                else
                {
                    divamod.style.display="block";
                    lblMsg.innerText=result;
                }
            }
        }

        function fnDelete(result)
          {
            lblMsg = document.getElementById("lblmsg");

            if (result.includes("already deleted")) {
                lblMsg.innerHTML = result
                return;
            }
                 fnDelDisErr("Purchase Return", result, "Deletion", "Deleted",lblMsg  );
          }
        
        
         
          function fnclear()
        {
              
                  fnElements();
                  
                   if(ModeFlag==false) 
                        {
                        txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
                        txt_Supplier.value="";
                        txt_Supplierid=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_lstitems");
                        txt_Supplierid.value="";
                        txt_Supplier.disabled=false;
                        txt_Supplierid.disabled=false;
                        txt_VONumber.value="";
                        txt_Date.value=hid_Date.value; 
                        var divaadd=document.getElementById("divadd");
                        divadd.style.display ="block";
                        chk_Vat.disabled=true;
                        chk_Vat.checked=false;
                        chk_GST.checked=true;
                        chk_GST.disabled=true;
                        cbo_Tax.disabled=true;
                        txt_Reference.value="";
                        cbo_Tax.value="-1";
                        cbo_StockPoint.disabled=false;
                        cboGSTScheme.disabled=true; 
              //          cbo_StockPoint.value="-1";
                        hid_pr.value="0";
                        cbo_Against.value="2";
                        txt_Remarks.value="";
                        cboType.value="-1";
                        hidSupplierStateID.value = "0";
                        cboGSTScheme.value = "0";
                        lblStatus.innerText = "";
                        postBackHiddenField(pageCtrlBaseStr + "hid_SessionClear");
                        postBackHiddenField(pageCtrlBaseStr + "HidSTkClear");
                   }
                    if(ModeFlag==true) 
                    {
                    txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
                    txt_Supplier.disabled = true;
                    txt_Supplierid=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_lstitems");
                    txt_Supplierid.disabled = true;
                    cbo_Against.disabled=true;
                    chk_Vat.checked=false;
                    chk_Vat.disabled=true;
                    cbo_Tax.disabled=true;
                    btnSearch.style.display="none";
                    txt_Remarks.value="";
               //     btnNew.style.display="none";
                   if (gvoc!= null)
                   {
                    for(i=0;i<gvoc.rows.length;i++)
                    {
                       gvoc.rows[i].cells[gvoc.rows[i].cells.length-1].style.display="none";
                       gvoc.rows[i].cells[gvoc.rows[i].cells.length-2].style.display="none";
                    }
                      gvoc.disabled=true;
                    }

                     }
                     
                  
                  if(ModeF=="")
                {
                    txt_VONumber.value="";
                    txt_Date.value=hid_Date.value;
                    cbo_Tax.disabled=true;
                    txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
                    txt_Supplier.value="";
                    txt_Supplier.disabled=false;
                    txt_Supplierid=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
                    txt_Supplierid.value="";
                    cbo_Against.disabled=false;
                    chk_Vat.checked=false;
                    chk_GST.checked=true;
                    chk_GST.disabled=true;
                    document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").disabled=false;
                    document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").disabled=false;
                    btnSearch.style.display="block";
                  //  btnNew.style.display="block";
                    txt_Reference.value="";
                    hid_pr.value="0";
                    cbo_Against.value="2";
                    cbo_StockPoint.disabled=false;
                    cboType.value="-1";
                    postBackHiddenField(pageCtrlBaseStr + "hid_SessionClear");
                  //  postBackHiddenField(pageCtrlBaseStr + "HidSTkClear");
                }
                    
                  ModeF="";
                    
                   
 
              
                 var  GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
                 if(GridBtnAdd!=null)
                 GridBtnAdd.style.display="none";
                 
                 var GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
                 if(GridBtnUpdate!=null)
                 GridBtnUpdate.style.display="none";
                 
                 var GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
                 if(GridBtnClear!=null)
                 GridBtnClear.style.display="none";
                    
                    for(i=0;i<gv_ID.rows.length;i++)
                    {
                        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
                        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
                    }
                    
                    gv_ID.disabled=true;
                    
                    
                 var grdOthercharge1 =document.getElementById("IdeatecTransaction_ContentPlaceHolder1_FIFTHLEVEL_SECONDLEVEL_" + "GV_IdeaGrid");
                    
                 var  GridOtherBtnAdd =document.getElementById( pageCtrlStroc + "GridView_btnAdd");
                 if(GridOtherBtnAdd!=null)
                 GridOtherBtnAdd.style.display="none";
                 
                 var GridOtherBtnUpdate =document.getElementById( pageCtrlStroc + "GridView_btnUpdate");
                 if(GridOtherBtnUpdate!=null)
                 GridOtherBtnUpdate.style.display="none";
                 
                 var GridOtherBtnClear=document.getElementById( pageCtrlStroc + "btnClear");
                 if(GridBtnClear!=null)
                 GridOtherBtnClear.style.display="none";
                    
               if (grdOthercharge1 != null)
              {     
                  for(i=0;i<grdOthercharge1.rows.length;i++)
                   {
                   grdOthercharge1.rows[i].cells[grdOthercharge1.rows[i].cells.length-2].style.display="none";
                   grdOthercharge1.rows[i].cells[grdOthercharge1.rows[i].cells.length-1].style.display="none";
                    }
                    grdOthercharge1.disabled=true;
             }   
             
         
         
                    if(gvtotal!=null)
                    gvtotal.disabled = true
                    
                      if(gvtax!=null)
                     gvtax.disabled = true;
                    
                   
                   if (btnOtherGridUpdate!=null)
                    btnOtherGridUpdate.disabled = true;
                    
          
                    
                   //btn_Item.style.display="none";
                  
                    fnusctrl_Clear();
                  var si_mode=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode");      
                  si_mode="0";
               
                    if( ModeF!=1)
                    {
                         
                    }
                      
                    
                }
 
        
        
        
        
        
        
        
////        
////         function fnclear()
////           {    
////                    fnElements();
////                    
////                    
////                    
////                         
////            if(ModeFlag==false)
////                {
////                
////               
////                  txt_VONumber.value="";
////                   txt_Date.value="";
////                   txt_Reference.value="";
////                   txt_Supplier.value="";
////                   txt_Remarks.value="";
//// 
////                    cbo_Tax.value="-1";
////                    cbo_StockPoint.value="-1";
//// 
////                }
////                
////                
////                 if(ModeFlag==true) 
////                    {
////                    
////                    if (gvoc!= null)
////                   {
////                    for(i=0;i<gvoc.rows.length;i++)
////                    {
////                       gvoc.rows(i).cells(gvoc.rows(i).cells.length-1).style.display="none";
////                       gvoc.rows(i).cells(gvoc.rows(i).cells.length-2).style.display="none";
////                    }
////                      gvoc.disabled=true;
////                    }

////                    
////                    }
////                
////                
////                    cbo_StockPoint.disabled=true;
////                    cbo_Tax.disabled=true;
////                    chk_Vat.disabled=true;
//////                    
//////                    btn_OtherGridAdd.style.display="none";
//////                 
//////                    btn_OtherGridReset.style.display="none";
////                    btn_item.style.display="none";
////                
////                  
//////               


////          
////        
////                for(i=0;i<gv_ID.rows.length;i++)
////                    {
////                        gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-1).style.display="none";
////                        gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-2).style.display="none";
////                    }
////                        gv_ID.disabled=true;
////   
////                 var  GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
////                 if(GridBtnAdd!=null)
////                 GridBtnAdd.style.display="none";
////                 
////                 var GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
////                 if(GridBtnUpdate!=null)
////                 GridBtnUpdate.style.display="none";
////                 
////                 var GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
////                 if(GridBtnClear!=null)
////                 GridBtnClear.style.display="none";

////                        var grdOthercharge1 =document.getElementById( pageCtrlBaseStr + "grdOthercharge");
////                if (grdOthercharge1 != null)
////                    {     
////                        for(i=0;i<grdOthercharge1.rows.length;i++)
////                            {
////                        grdOthercharge1.rows(i).cells(2).style.display="none";
////                        grdOthercharge1.rows(i).cells(3).style.display="none";
////                            }
////                        grdOthercharge1.disabled=true;
////                    }       
////                        var grdTax =document.getElementById( pageCtrlBaseStr + "gvTax");
////             
////                if (grdTax != null)
////                    {  
////                grdTax.disabled=true;
////                   }
////              
////              fnusctrl_Clear();
////            }
////            
////            
 





                 
                    function fnChangeGrid()
                    {
                        fnElements();
                        if(cbo_Against.value=="1")
                        {
                          
                          
                           
                            postBackHiddenField(pageCtrlBaseStr+"HidGridChangeIndex");
                    
                            return true;

                        }
                       else
                        {
                           
                           postBackHiddenField(pageCtrlBaseStr+"HidGridChangeIndex") ;
                            return true;

                        }
                        return false;
                     }
                    
                 
         
         
//          function RequestHandlerload() 
//                {
//                
//                  Sys.WebForms.PageRequestManager.getInstance().add_endRequest(fnpageload);
//                } 
//            
//            function fnpageload()
//                {
//                      var ctrl_mode=document.getElementById(ctrlBasestr + "AMDVC_" +"ctrlmode");
//                      var  strck=ctrl_mode.value;
//                      
//                       if(strck=="1")
//                        { 
//                        var divaadd=document.getElementById("divadd");
//                        divadd.style.display ="none";
//                  
//                        var divamod=document.getElementById("divmoddel");
//                        divamod.style.display="block";
//                        }
//                        strck="0";
//                }
//                
                 
                 
              function fn_ChkVat()
                    {
                      fnElements();
                      
                       if(gv_ID.rows.length<=1 || gv_ID==null )
                        {
                        if(chk_Vat.checked==true)
                            {
                           if(cbo_Tax.length=2)       
                            cbo_Tax.selectedIndex=1;
                            else
                            cbo_Tax.value="-1"; 
                            
                            cbo_Tax.disabled=true; 
                            }
                            else
                            {
                            cbo_Tax.disabled=false; 
                            }
                        return false;
                        }
                        else
                        {
                           if(chk_Vat.checked==false)
                            {
                              cbo_Tax.disabled=false;
                              hid_ChangeIndex.value="1";
                              postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
                              return true;
                            }
                            else
                            {
                              cbo_Tax.value="-1"; 
                              cbo_Tax.disabled=true; 
                              hid_ChangeIndex.value="2";
                              postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
                              return true;
                            }
                        }
                        return false;
                    }
               
               
               
                function fnOpenPopUp()
                    {
                    
                    var strerrmsg="";
                     
                    fnElements();
                    txt_Supplierid=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
                    hid_SupplierID.value=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value;
                    txtNOid=document.getElementById(Gridctrlstr+"txt_No_id"); 
                     
                    if(trimAll(txt_Supplierid.value)=="")
                         strerrmsg+="Supplier\n";


                    if(strerrmsg!="")
                    {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                    }
                    else
                    {   
                    if (cbo_Against.value==2)
                    {
                    if(trimAll(txtNOid.value)=="")
                     {
                       if(trimAll(hidMultiUomController.value)=="1")
                           window.open("../Search/GN_PRRepSearch.aspx?dtnm=SessPurRet1&against=2&tgnm=sr_PurchaseRtnRep1&dtfieldnm=Item_DetailId_id&chkRQ=1&pkfieldnm=IA22__purchaseReceiptdetailid&uomscale=IA10__Uomscale&Dt=" + txt_Date.value + "&supplierid=" + txt_Supplierid.value + "&GUID=" + hidSessionId.value);
                       else
                           window.open("../Search/GN_PRRepSearch.aspx?dtnm=SessPurRet&against=2&tgnm=sr_PurchaseRtnRep&dtfieldnm=Item_DetailId_id&chkRQ=1&pkfieldnm=IA22__purchaseReceiptdetailid&uomscale=IA10__Uomscale&Dt=" + txt_Date.value + "&supplierid=" + txt_Supplierid.value + "&GUID=" + hidSessionId.value);
                     }
                    else
                     {
                        if(trimAll(hidMultiUomController.value)=="1")
                            window.open("../Search/GN_PRRepSearch.aspx?dtnm=SessPurRet&against=2&tgnm=sr_PurchaseRtnRep1&dtfieldnm=Item_DetailId_id&chkRQ=1&pkfieldnm=IA22__purchaseReceiptdetailid&uomscale=IA10__Uomscale&Dt=" + txt_Date.value + "&supplierid=" + txt_Supplierid.value + "&RepNoid=" + txtNOid.value + "&GUID=" + hidSessionId.value);
                       else
                            window.open("../Search/GN_PRRepSearch.aspx?dtnm=SessPurRet&against=2&tgnm=sr_PurchaseRtnRep&dtfieldnm=Item_DetailId_id&chkRQ=1&pkfieldnm=IA22__purchaseReceiptdetailid&uomscale=IA10__Uomscale&Dt=" + txt_Date.value + "&supplierid=" + txt_Supplierid.value + "&RepNoid=" + txtNOid.value + "&GUID=" + hidSessionId.value);
                     }
                    }
                    else
                    {
                    if(trimAll(txtNOid.value)=="")
                      {
                       if(trimAll(hidMultiUomController.value)=="1")
                           window.open("../Search/GN_PRDCBillSearch.aspx?dtnm=SessPurRet&tgnm=sr_PurchaseRtnDcPur1&dtfieldnm=Item_DetailId_id&chkRQ=1&pkfieldnm=IA22__DCPurchaseBillDetailid&uomscale=IA10__Uomscale&Dt=" + txt_Date.value + "&supplierid=" + txt_Supplierid.value + "&GUID=" + hidSessionId.value);
                       else
                           window.open("../Search/GN_PRDCBillSearch.aspx?dtnm=SessPurRet&tgnm=sr_PurchaseRtnDcPur&dtfieldnm=Item_DetailId_id&chkRQ=1&pkfieldnm=IA22__DCPurchaseBillDetailid&uomscale=IA10__Uomscale&Dt=" + txt_Date.value + "&supplierid=" + txt_Supplierid.value + "&GUID=" + hidSessionId.value);
                      }  
                    else
                     {
                       if(trimAll(hidMultiUomController.value)=="1")
                           window.open("../Search/GN_PRDCBillSearch.aspx?dtnm=SessPurRet&tgnm=sr_PurchaseRtnDcPur1&dtfieldnm=Item_DetailId_id&chkRQ=1&pkfieldnm=IA22__DCPurchaseBillDetailid&uomscale=IA10__Uomscale&Dt=" + txt_Date.value + "&supplierid=" + txt_Supplierid.value + "&RepNoid=" + txtNOid.value + "&GUID=" + hidSessionId.value);
                       else
                           window.open("../Search/GN_PRDCBillSearch.aspx?dtnm=SessPurRet&tgnm=sr_PurchaseRtnDcPur&dtfieldnm=Item_DetailId_id&chkRQ=1&pkfieldnm=IA22__DCPurchaseBillDetailid&uomscale=IA10__Uomscale&Dt=" + txt_Date.value + "&supplierid=" + txt_Supplierid.value + "&RepNoid=" + txtNOid.value + "&GUID=" + hidSessionId.value);
                     }   
                    }
                }
            }
               


              function fnagainstgrid()
                {
            
                    postBackHiddenField(pageCtrlBaseStr+"Hid_against");
                    }
//    function fnFormatGrid()
//            {
//            
//                var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
//                  var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
//        //    alert(hid_GridFormat.value)
//                  if(trimAll(hid_GridFormat.value)!="")
//                  {
//                    var strData =hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
//                    fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
//                  }
//            }
//            
            
            
            
            
         function fnSupplierSearch(flag)
        {
            if(flag==1)
                window.open("../General/GN_SupplierPopup.aspx?pathflag=11"); 
            if(flag==2)
            window.open("../Masters/Supplier.aspx?popup=1&Suppliername="+document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value);
                //window.open("../Masters/Supplier.aspx?popup=1"); 
            if(flag==3)
                window.open("../Masters/Item.aspx?popup=1"); 
        }
  
        function fnsupplierAssign(result)
        {
       
            var strsupplierid= result.split(":");
            txt_Supplierid=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
            txt_Supplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
            txt_Supplierid.value=strsupplierid[0];
            txt_Supplier.value=strsupplierid[1];
            fnSupplierselected();
        }

        function fnSupplierselected()
        {
      
            fnElements();
             fnclearCtrl();
            if (gv_ID!=null)
            {  
                if (gv_ID.rows.length > 1)
                {
                    txt_Supplierid.value = document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value;
                    postBackHiddenField(pageCtrlBaseStr+'hidSupplierselect');
                }   
                else
                {
                    txt_Supplierid.value = document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value;
                }
            }
            txt_Supplierid.value = document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value; 
            strparam = fnconcat("SupplierID" , OleDbTypeInteger  ,txt_Supplierid.value,0);   
            fnCallWS("PurchaseReturnService",strparam,"GetSupplierGST","fnSupplierGST")
           postBackHiddenField(pageCtrlBaseStr+"hidSupplierselect");
           fnclearCtrl();
        }   
 
 
 
 function fnclearCtrl()
            {
                fnGetGridElements();
             
                    txtRate.value="";
                    txtQty.value="";
                    txtuom.value="";
                    txtuomid.value="";
                    txtAmount.value="";
                    txt_Uomscale.value="";
                    txttaxpercent.value="";
                    txttaxid.value="";
                    txtitem.value="";
                    txtDelFlg.value="";
                    txt_CR.value="";
                    txtBaseRate.value="";
                    txtBaseQty.value="";
                    txtBaseUom.value="";
                    txtBaseUomId.value="";
                    txt_Baseuomscale.value = "";
                    txt_Packing.value = "";
                    txt_SerialNoType.value = "";
                    txt_SerialNoName.value = "";
                    txthsnid.value = ""
                    txthsn.value = "";
                    ddItemDetailId.value = "";
                    txtDetailId.value = "";
                    ddItemDetailIdid.value = "";
                    txt_RefNo.value = "";
              
            }

function fnStockPointChanged(){                        
            postBackHiddenField("IdeatecTransaction_ContentPlaceHolder1_hid_SessionClear");
      }
  
  function fnSupplierGST(result)
        {          
         var strerrmsg="";
         strmessage = "";  
         fnElements();
         var res = result;
         var det = res.split("^");
         hidSupplierStateID.value=det[0];
         hidSupplierGST.value = det[1];
           
           if(det[2] > 0)
          {
          cboGSTScheme.value=det[2]        
          }
          else
          {
          cboGSTScheme.value="0"
          }
           
           if(det[2] != 4){
           if(det[0] <= 0)
            {
             if (fnCompareDt(txt_Date.value,hidGSTApplicableDate.value) != 2)
                {
                strerrmsg+="Supplier State\n";
                }
            }
            if (det[1] != 1){
                if (fnCompareDt(txt_Date.value,hidGSTApplicableDate.value) != 2)
                {
                strerrmsg+="Supplier GST No\n";
                 }
               }  
              } 
            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value = "";
                document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").value= "";
                return false;
            }
           else
         return true;
         } 
      
      function fn_ChkGST()
    {
      fnElements();
     
   var chk_Vat= document.getElementById(pageCtrlBaseStr+"chkVat");
   var cbo_Tax=document.getElementById(pageCtrlBaseStr+"cboTax");
   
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
     //pnlchkVat.style.display = "block"; 
   }   
  postBackHiddenField(pageCtrlBaseStr+"Hidvat_tax");
  postBackHiddenField(pageCtrlBaseStr+'hid_SessionClear'); 
  }
      
 