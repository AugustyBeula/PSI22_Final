// JScript File
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var strService="DCPurchaseService";
  var Pagemasterctrl="IdeatecTransaction";
  var Pagecontentholder="ContentPlaceHolder1";
  var Pagectrlstr=Pagemasterctrl +"_" + Pagecontentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var PagectrlBasestr=Pagemasterctrl +"_" + Pagecontentholder+"_" ;
  var ctrlBasestrDollar=Pagemasterctrl +"$" + Pagecontentholder+"$" ;
  //  var Pagectrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";

  var txt_VNO;
  var txt_Date;
  var hid_pyear;
  var hid_po;
  var txt_Reference;
  var txt_Supplier;
  var txt_SupplierID;
  var txt_SuppRefNo;
  var txt_SuppDate;
  var txt_StockPoint;
  var txt_StockPointID;
  var txt_Remarks;
  var chk_Completed;
  var chk_Cancel;
  var gv_ID;
  var cboAgainst;
  var hid_Date;
  var hid_StockPoint;
  var usrctrlSupplier_id;
  var usrctrlSupplier_txtsearch;
  var btnNew;  
  var btnSearch;
  var hidPO_Date;
  var strcheckdate=""; 
  var hidMultiUomController;
  var btnBarcode;
  var hidSupplierSelect;
  var hidSupplierID;
  var hidSupplierName;
  var hidSessionId;

   function fnservice()
           {    
                return strService;
           }
            function fnPageElements()
                {    
                    txt_VNO=document.getElementById(PagectrlBasestr+"txtVNO");      
                    txt_Date=document.getElementById(PagectrlBasestr+"txtDate");
                    hid_Date=document.getElementById(PagectrlBasestr+"hidDate");
                    hid_pyear=document.getElementById(PagectrlBasestr+"hidpyear");
                    hiddc=document.getElementById(PagectrlBasestr+"hiddc");
                    txt_Reference=document.getElementById(PagectrlBasestr+"txtReference");
                    txt_Supplier=document.getElementById(PagectrlBasestr+"txtSupplier");
                    txt_SupplierID=document.getElementById(PagectrlBasestr+"hidsupplier");
                    txt_SuppRefNo=document.getElementById(PagectrlBasestr+"txtSuppRefNo");
                    txt_SuppDate=document.getElementById(PagectrlBasestr+"txtSuppDate");                    
                    txt_StockPointID=document.getElementById(PagectrlBasestr+"ddstockpoint");
                    txt_Remarks=document.getElementById(PagectrlBasestr+"txtRemarks");
                    hid_po=document.getElementById(PagectrlBasestr+"hidpo");
                    chk_Completed = document.getElementById(PagectrlBasestr + "chkCompleted");
                    chk_Cancel = document.getElementById(PagectrlBasestr + "chkCancel");
                    gv_ID=document.getElementById(Pagectrlstr+"GV_IdeaGrid");
                    cboAgainst=document.getElementById(PagectrlBasestr+"cboAgainst");
                    hid_StockPoint=document.getElementById(PagectrlBasestr+"hidStockPoint");
                    usrctrlSupplier_id=document.getElementById(PagectrlBasestr+"usrctrlSupplier_id");
                    usrctrlSupplier_txtsearch=document.getElementById(PagectrlBasestr+"usrctrlSupplier_txtsearch");
                    btnNew=document.getElementById(PagectrlBasestr+"btnnew");
                    btnSearch=document.getElementById(PagectrlBasestr+"btnSearch");
                    hidPO_Date=document.getElementById(PagectrlBasestr+"hidPODate");
                    hidSupplierSelect=document.getElementById(PagectrlBasestr+"hidSupplierSelect");
                    hidMultiUomController=document.getElementById(PagectrlBasestr+"hidMultiUomController");
                    btnBarcode=document.getElementById(PagectrlBasestr+"btnBarcode"); 
                    hidSupplierID=document.getElementById(PagectrlBasestr+"hidSupplierID");
                    hidSupplierName=document.getElementById(PagectrlBasestr+"hidSupplierName");
                    hidSessionId = document.getElementById(PagectrlBasestr + "hidGID");
                }
         
//    function fnSupplierTxtchange()
//     {
//       fnPageElements()
//       hidSupplierID.value= usrctrlSupplier_id.value;
//       hidSupplierName.value= usrctrlSupplier_txtsearch.value;
//       postBackHiddenField(PagectrlBasestr+'hidSupplierSelect');
//     }     
    function fnSupplierselected()
    {
        fnPageElements()
       // clearboxes();
         
       if (gv_ID!=null)
       {  
            if (gv_ID.rows.length > 1)
            {   
                txt_SupplierID.value = usrctrlSupplier_id.value;
                hidSupplierID.value= usrctrlSupplier_id.value;
                hidSupplierName.value= usrctrlSupplier_txtsearch.value;
                postBackHiddenField(PagectrlBasestr+'supplierselected');
            }   
            else
            {
                txt_SupplierID.value = usrctrlSupplier_id.value;
                hidSupplierID.value= usrctrlSupplier_id.value;
                hidSupplierName.value= usrctrlSupplier_txtsearch.value;
            }
       }    
             txt_SupplierID.value = usrctrlSupplier_id.value;
             hidSupplierID.value= usrctrlSupplier_id.value;
             hidSupplierName.value= usrctrlSupplier_txtsearch.value;
//              if(hidSupplierID.value=="")
//                    btnNew.value="New";                 
//                else
//                    btnNew.value="View"
             postBackHiddenField(PagectrlBasestr+'hidSupplierSelect');
    }
         
         
      function AgainstChanged()
      {
        fnPageElements();
        fnElements();        
        usrctrlSupplier_id.value=hidSupplierID.value;
        usrctrlSupplier_txtsearch.value=hidSupplierName.value;            
        postBackHiddenField(PagectrlBasestr+"hidAChange");
      }
         
        function fnaggrid()
        {
            fnPageElements();
            fnElements();
   
            if(cboAgainst.value=="1")
                {
//                    btn_PartNumber.style.display="table-cell"
                    
                    if(gv_ID!=null)
                        {
                            for(i=0;i<gv_ID.rows.length;i++)
                                {
                                    gv_ID.rows[i].cells[1].style.display="none";
                                 //   gv_ID.rows(i).cells(16).style.display="none"; //shan
                                                                               
                                }
                                
                             for(i=0;i<gv_ID.rows.length;i++)
                                {
                                    gv_ID.rows[i].cells[3].style.display="none";
                                }
                                
                             for(i=0;i<gv_ID.rows.length;i++)
                                {
                                    gv_ID.rows[i].cells[5].style.display="table-cell";
                                }      
                        }
                }
            else
                {
                  //shan  btn_PartNumber.style.display="none"
                    if(gv_ID!=null)
                        {
                            for(i=0;i<gv_ID.rows.length;i++)
                                {
                                    gv_ID.rows[i].cells[1].style.display="table-cell";
                                 //   gv_ID.rows(i).cells(16).style.display="table-cell";
                                    
                                }
                             for(i=0;i<gv_ID.rows.length;i++)
                                {
                                    gv_ID.rows[i].cells[3].style.display="table-cell";
                                }
                                
                             for(i=0;i<gv_ID.rows.length;i++)
                                {
                                    gv_ID.rows[i].cells[5].style.display="none";
                                }      
                        }
                }
     }       
      
    
     //Ramakrishnan 17-Sep-2011
            function fnSupplierValidate()
             {
               fnPageElements();
                if(trimAll(document.getElementById(PagectrlBasestr+"usrctrlSupplier_id").value)=="" || trimAll(document.getElementById(PagectrlBasestr+"usrctrlSupplier_id").value)=="0")
                 {
                    btnNew.value="New";
                    hidSupplierID.value="";
                    hidSupplierName.value="";
                 }   
                else
                    btnNew.value="View"
             }
    
     function fnSupplierSearch(flag)
        {
            if(flag==1)
                window.open("../General/GN_SupplierPopup.aspx?pathflag=11"); 
            if(flag==2)
               {
                if(cboAgainst.value=="2")
                  {
                     if(trimAll(hidSupplierID.value)!="")
                        window.open("../Masters/Supplier.aspx?id="+hidSupplierID.value+"&popup=1"); 
                  }    
                else
                  {
                     if(trimAll(hidSupplierID.value)!="")
                        window.open("../Masters/Supplier.aspx?id="+hidSupplierID.value+"&popup=1"); 
                     else
                        window.open("../Masters/Supplier.aspx?popup=1&Suppliername="+document.getElementById(PagectrlBasestr+"usrctrlSupplier_txtsearch").value);    
                  }
                }  
//            if(flag==3)
//                window.open("../Masters/Item.aspx?popup=1"); 
           
        }
  
        function fnsupplierAssign(result)
        {   
            if(result!=1)
            {
               var strsupplierid= result.split(":");
               txt_SupplierID=document.getElementById(PagectrlBasestr+"usrctrlSupplier_id");
               txt_Supplier=document.getElementById(PagectrlBasestr+"usrctrlSupplier_txtsearch");
               txt_SupplierID.value=strsupplierid[0];
               txt_Supplier.value=strsupplierid[1];
               fnSupplierselected();
            }
           else
            {  
               txt_SupplierID=document.getElementById(PagectrlBasestr+"usrctrlSupplier_id");
               txt_Supplier=document.getElementById(PagectrlBasestr+"usrctrlSupplier_txtsearch");
               txt_SupplierID.value=hidSupplierID.value;
               txt_Supplier.value=hidSupplierName.value;
               fnSupplierselected();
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
                    
                                    
                     if(trimAll(txt_SupplierID.value)=="" || trimAll(usrctrlSupplier_id.value)=="") 
                        strerrmsg+="Supplier Name\n"; 
                        
                        
//                     if(trimAll(txt_SuppRefNo.value)=="") 
//                        strerrmsg+="Supplier Ref No\n"; 
                        
//                     if(trimAll(txt_SuppRefNo.value)!="") 
//                     if(trimAll(txt_SuppDate.value)=="") 
//                        strerrmsg+="Supplier Date\n"; 
                     
                     
                    
                      
                    if(trimAll(hid_Date.value)!="" && trimAll(txt_Date.value)!="" ) 
                    if(fnCompareDt(txt_Date.value,hid_Date.value)==1)
                    strerrmsg+="DC Purchase Date should be Less than or Equal to Current Date\n";
                    else
                    {
                    var strErrdt=fnChkFinDate(txt_Date.value,"DC Purchase");
                    if(strErrdt!="1")
                    strerrmsg +=strErrdt;
                    }    
                      
                     if(fnCompareDt(hidPO_Date.value,txt_Date.value)==1) 
                      strerrmsg+=" PO Date cannot be greater than DC Purchase date\n";     
                      
                     if(fnCompareDt(txt_SuppDate.value,txt_Date.value)==1) 
                      strerrmsg+=" Supplier DC Date cannot be greater than DC Purchase date\n";   
                      
                     if(trimAll(txt_StockPointID.value)=="-1") 
                        strerrmsg+="Stock point\n"; 
                     
                     if(gv_ID==null)
                          strerrmsg+="DC Purchase Item Details\n";
                         if (gv_ID!=null)
                         {  
                             if (gv_ID.rows.length<=1)
                              strerrmsg+="DC Purchase Item Details\n";
                         }       
                    if(txt_Remarks.value.length>1000) 
                     strerrmsg+="Remarks length with in  1000 Characters";                
                     
                     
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
                 fnElements();
                 
                     
                  var strparam="";
                 
                  switch(methodType)
                      {
                          case "insert":
                            if(updateChecking()==true)
                             {
                                ModeFlag=true;
                                var intcomp=0;
                                var intcan=0;
                                
                                if (chk_Completed.checked )
                                {
                                    intcomp=1;
                                }
                                else
                                {
                                    intcomp=0;
                                }
                                
                                if (chk_Cancel.checked)
                                {
                                    intcan=1;
                                }
                                else
                                {
                                    intcan=0;
                                }
                                
                               if(cboAgainst.value=="2")
                               var strretdate = fndateCheck();
                               else
                                var strretdate=true;
                           
                               if(strretdate==true)
                               {
                                strparam = fnconcat("DCPurchaseID" , OleDbTypeInteger  ,0,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hid_pyear.value,1);
                                strparam += fnconcat("No" , OleDbTypeInteger  , 0,1);
                                strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                                strparam += fnconcat("Against" , OleDbTypeInteger  ,cboAgainst.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger , txt_SupplierID.value,1);
                                strparam += fnconcat("SupplierDCNo" , OleDbTypeVarChar , txt_SuppRefNo.value,1);
                                strparam += fnconcat("SupplierDCDate" , OleDbTypeDBDate , txt_SuppDate.value,1);
                                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric ,"totqty",1);
                                strparam += fnconcat("TotalAmount" , OleDbTypeNumeric ,"totamt",1);
                                strparam += fnconcat("StockPointID" , OleDbTypeInteger  , txt_StockPointID.value,1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks.value),1);
                                strparam += fnconcat("Completed" , OleDbTypeInteger  ,intcomp,1);
                                strparam += fnconcat("Cancelled" , OleDbTypeInteger  ,intcan,1);
                                strparam += fnconcat("CreatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                                strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger  ,"empid",1);
                                strparam += fnconcat("UpdatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                                strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeInteger  ,"empid",0);
                                return strparam + "^" + hidqtyoverridable.value + "^" + hidMultiUomController.value + "^" + hidSessionId.value;
                               break;
                                    }
                                    else
                                    alert( "Date Should be >= PO.Date (More than One)\n");
                                    strcheckdate="";
                                    return "";
                                    break;
                                }
                               else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }   
                         
                              
                        case "update":
                         if(updateChecking()==true)
                             {
                                ModeFlag=true;
                                var intcomp=0;
                                var intcan=0;
                                
                                if (chk_Completed.checked )
                                {
                                    intcomp=1;
                                }
                                else
                                {
                                    intcomp=0;
                                }
                                
                                if (chk_Cancel.checked)
                                {
                                    intcan=1;
                                }
                                else
                                {
                                    intcan=0;
                                }
                                
                             
                                strparam = fnconcat("DCPurchaseID" , OleDbTypeInteger  ,hiddc.value,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hid_pyear.value,1);
                                strparam += fnconcat("No" , OleDbTypeInteger  , 0,1);
                                strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                                strparam += fnconcat("Against" , OleDbTypeInteger  ,cboAgainst.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                                strparam += fnconcat("SupplierID" , OleDbTypeInteger , txt_SupplierID.value,1);
                                strparam += fnconcat("SupplierDCNo" , OleDbTypeVarChar , txt_SuppRefNo.value,1);
                                strparam += fnconcat("SupplierDCDate" , OleDbTypeDBDate , txt_SuppDate.value,1);
                                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric ,"totqty",1);
                                strparam += fnconcat("TotalAmount" , OleDbTypeNumeric ,"totamt",1);
                                strparam += fnconcat("StockPointID" , OleDbTypeInteger  , txt_StockPointID.value,1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks.value),1);
                                strparam += fnconcat("Completed" , OleDbTypeInteger  ,intcomp,1);
                                strparam += fnconcat("Cancelled" , OleDbTypeInteger  ,intcan,1);
                                strparam += fnconcat("CreatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                                strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger  ,"empid",1);
                                strparam += fnconcat("UpdatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                                strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeInteger  ,"empid",0);
                                return strparam + "^" + hidqtyoverridable.value + "#" + hid_StockPoint.value + "^" + txt_VNO.value + "^" + hidMultiUomController.value + "^" + hidSessionId.value;
                                break;
                                 }
                               else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }   
//                            
                        case "delete":
                              ModeFlag=true;
                              
                               strparam = fnconcat("DCPurchaseID" , OleDbTypeInteger  ,hiddc.value,1);
                               strparam += fnconcat("StockPointID" , OleDbTypeInteger  , txt_StockPointID.value,1);
                               strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,0);
                               
                               return strparam + "^" + txt_VNO.value + "^" + hidSessionId.value;
                               
                               break;
                            //                        

                      case "clear":
                          return hidSessionId.value;

                          case "Search":                                                                 
                                    return "../Search/Search2005.aspx?tgnm=sr_DCPurchase";
                                break;
                               
                            case "Report":
                                 window.open("../Reports/RP_DcPurchaseReg.aspx");
                                  
                                break;
                             
                        case "print":
                               hiddc=document.getElementById(PagectrlBasestr+"hiddc");
                               window.open("../Reports/RP_DcPurchase.aspx?DcPurchaseID="+hiddc.value);
                               break;
                      }
        
            }
     
     
     
     
         function updateChecking()
            {
              fnElements();
              if(trimAll(txtItemId.value)=="")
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
                  fnDisErr("DC Purchase : "+result, 1, "Insertion", "Inserted" ,lblMsg );
                  else
                  fnDisErr("DC Purchase ",result, "Insertion", "Inserted" ,lblMsg );
              }
              else
              {
                  if(result.indexOf(":")!="-1")  //Insertion Success Checking 
                  {
                           var dcid = new Array();
                            dcid= result.split(":");
                           if(fnIsValidNumber(dcid[1])==true)
                          {
                            txt_VNO=document.getElementById(PagectrlBasestr+"txtVNO");   
                            txt_VNO.value = dcid[1]
                          hiddc=document.getElementById(PagectrlBasestr+"hiddc");
                          hiddc.value =  dcid[0];
                          lblMsg.innerHTML ="<b>New  DC Purchase :"+ dcid[1]+ " </b>  Successfully Saved."
                          btnBarcode=document.getElementById(PagectrlBasestr+"btnBarcode");   
                          if(btnBarcode!=null)
                          btnBarcode.style.display="table-cell";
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
                fnDisErr("DC Purchase", result, "Updation", "Updated",lblMsg  );
                fnusrctrl_moddelBlock();
              }
             else
               {
                    if(parseInt(result) >="1")
                    {
                        if (fnIsValidNumber(result) == true) //shan
                        {
                            fnDisErr("DC Purchase", result, "Updation", "Updated", lblMsg);
                            fnctrlSetting();
                        }
                        else
                        {
                            divamod.style.display = "table-cell";
                            lblMsg.innerText = result;
                        }
                     }
                 else
                 {
                    if(result.indexOf(",")!="-1")  //Stock Success - Item Deletion Checking 
                    {
                        if(fnIsValidNumber(result)==true) //shan
                        { 
                            var arRetData = new Array();
                            arRetData= result.split(",");
                            if(arRetData[0]=VOUCHERRELOAD)
                            lblMsg.innerText=arRetData[1];
                            fnclear();
                            fnAddctrlSetting();
                            return;
                        }
                    }
                    else
                    {
                        divamod.style.display="table-cell";
                        lblMsg.innerText=result;
                    }
                        divamod.style.display="table-cell";
                        lblMsg.innerText=result;
                    }
              }
            
         }

        
        
         function fnDelete(result)
        {
             
                var lblMsg=document.getElementById("lblmsg");
                if(!isNaN(result))
                fnDelDisErr("DCPurchase", result, "Deletion", "Deleted",lblMsg);
                else if (result.includes("already deleted"))
                    lblMsg.innerHTML=result
                else
                fnDelErr("DCPurchase",lblMsg);
            }
        
         function fnclear()
           {    
                    fnPageElements();
                    fnElements();
                    
                    if(ModeFlag==true)
                    {
                    
                    usrctrlSupplier_id=document.getElementById(PagectrlBasestr+"usrctrlSupplier_id");
                    usrctrlSupplier_txtsearch=document.getElementById(PagectrlBasestr+"usrctrlSupplier_txtsearch");
                    usrctrlSupplier_id.disabled=true;
                    usrctrlSupplier_txtsearch.disabled = true;
                    document.getElementById(PagectrlBasestr+"usrctrlSupplier_lstitems").disabled = true;
                    btnSearch.style.display="none";
                    btnNew.style.display="none";
                    txt_StockPointID.disabled=true;
                //    txt_StockPointID.value="-1";
                    cboAgainst.disabled=true;
                    //hiddc.value="0";
                    }
                    
                    
                   if(ModeFlag==false)
                   {
                   usrctrlSupplier_txtsearch=document.getElementById(PagectrlBasestr+"usrctrlSupplier_txtsearch");
                   usrctrlSupplier_txtsearch.disabled = false;
                   document.getElementById(PagectrlBasestr+"usrctrlSupplier_lstitems").disabled = false;
                   txt_VNO.value="";
                   txt_Date.value="";
                   txt_Reference.value="";
                   txt_SuppRefNo.value="";
                   txt_SuppDate.value="";
                   txt_StockPointID.disabled=false;
                //   txt_StockPointID.value="-1";
                   txt_Remarks.value="";
                   hidSupplierID.value="";
                   hidSupplierName.value="";
                   cboAgainst.disabled=false;
                   txt_StockPointID.disabled=false;
                  //  hid_Date.value = ""
                   hiddc.value="0";
                    txt_SupplierID.value="";
                    cboAgainst.value="1";
                    hid_StockPoint.value ="";
                    usrctrlSupplier_id.value ="";
                    usrctrlSupplier_txtsearch.value="";
                    usrctrlSupplier_txtsearch.disabled = false
                    btnNew.style.display="table-cell";
                    btnSearch.style.display="table-cell";
                    btnBarcode.style.display="table-cell";
                    bolformreset = true;
                    
//                    btnBarcode=document.getElementById(PagectrlBasestr+"btnBarcode");   
//                      if(btnBarcode!=null)
//                          btnBarcode.style.display="none";
                   
                //    window.location.href="../General/GN_SupplierSearch.aspx?pathflag=2";  
               
               
                 postBackHiddenField(PagectrlBasestr+'formreset');
               
               
                   }
                   if (gv_ID!=null) 
                   {         
                  for(i=0;i<gv_ID.rows.length;i++)
                   {
                   gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
                   gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
                    }
                      gv_ID.disabled=true;
                   }

//                    btnNew.style.display="none";
//                btnSearch.style.display="none";
                    
                 var  GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
                 if(GridBtnAdd!=null)
                 GridBtnAdd.style.display="none";
                 
                 var GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
                 if(GridBtnUpdate!=null)
                 GridBtnUpdate.style.display="none";
                 
                 var GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
                 if(GridBtnClear!=null)
                 GridBtnClear.style.display="none";
                 
                 
          //     cboAgainst.disabled=true;
               
//                    btn_PONO.style.display="none";
//                    btn_PartNumber.style.display="none";
                 //   usrctrlSupplier_txtsearch.disabled=true
                    fnusctrl_Clear();
             }

 
    
  function fnGeneral()
             {
             
             // fnload(1);
              fnPageElements(); 

            }     



  function fndateCheck()
        {
            fnElements();

            if(gv_ID!=null) 
                if(gv_ID.rows.length<=1 || gv_ID==null)
                {
                    strcheckdate +="PO Rate Details \n"; 
                }
                else
                {
                    if (gv_ID!=null)
                    { 
                        for(i=1;i<=gv_ID.rows.length-1;i++)
                        {
                            hidPO_Date.value = gv_ID.rows[i].cells[21].innerHTML;
                            if(fnCompareDt(hidPO_Date.value,txt_Date.value)==1)
                                strcheckdate  = strcheckdate + gv_ID.rows[i].cells[21].innerHTML + "\n";
                        }
                    }
                }
                if(strcheckdate!="")
                return false;
                else
                return true;
        }
        
        function btnBarcode_Click()
            {
            //window.open("../Purchase/TN_BarCodes.aspx?popup=2&DCNo=" + txt_VNO.value + "&DCID=" + hiddc.value);
            window.open("../General/pageunderconstruction.aspx");
            }