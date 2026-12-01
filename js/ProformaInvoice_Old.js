 
  //var strService="ProformaInvoiceService";
  var strService="ProformaInvoiceService_Old";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
  var gridother=masterctrl +"_" + contentholder+"_" + "FIFTHLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";

  var txtPINVNO;
  var txtDate;
  var txtCustomer
  var txtReference;
  var txtCustRef;
  var txtValidity;
  var txtRemarks;
  var hidpb;
  var hidbranch;
  var hidpyear;
  var hidcustomerid;
  var gv_ID;
  var txt_Amount;
  var grdOthercharge;
  var cbo_Othercharges;                   
  var btnOtherGridAdd;
  var btnOtherGridUpdate;
  var btnOtherGridReset;
  var gvtotal;
  var btn_Item;
  var hid_Date;
  var txt_CustomerID;
  var ModeF="";
  var btnSearch;
  var btnNew;
  var gvoc;
  var gvtotal;
    function fnservice()
           {    
                return strService;
           }
            function fnElements()
                {    
            
                       txtPINVNO=document.getElementById(pageCtrlBaseStr+"txtPINVNO");
                       txtDate=document.getElementById(pageCtrlBaseStr+"txtDate");
                       txtCustomer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
                       txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
                       txtReference=document.getElementById(pageCtrlBaseStr+"txtReference");
                       txtCustRef=document.getElementById(pageCtrlBaseStr+"txtCustRef");
                       txtValidity=document.getElementById(pageCtrlBaseStr+"txtValidity");
                       txtRemarks=document.getElementById(pageCtrlBaseStr+"txtRemarks");
                       hidpb=document.getElementById(pageCtrlBaseStr+"hidpb");
                       hidbranch=document.getElementById(pageCtrlBaseStr+"hidbranch");
                       hidpyear=document.getElementById(pageCtrlBaseStr+"hidpyear");
                       hidcustomerid=document.getElementById(pageCtrlBaseStr+"hidcustomerid");
                       gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                       txt_Amount=document.getElementById(pageCtrlBaseStr+"txtAmount");
                       grdOthercharge=document.getElementById(pageCtrlBaseStr+"cboOthercharges");
                       btn_Item=document.getElementById(Gridctrlstr+"btn_Item");
                       hid_Date=document.getElementById(pageCtrlBaseStr+"hidDate");
                       cbo_Othercharges=document.getElementById(pageCtrlBaseStr+"cboOthercharges");
                       btnOtherGridAdd=document.getElementById(pageCtrlBaseStr+"btnOtherGridAdd");
                       btnOtherGridUpdate=document.getElementById(pageCtrlBaseStr+"btnOtherGridUpdate");
                       btnOtherGridReset=document.getElementById(pageCtrlBaseStr+"btnOtherGridReset");
                       gvtotal=document.getElementById(pageCtrlBaseStr+"gvtotal");
                       btnSearch=document.getElementById(pageCtrlBaseStr+"btnSearch");
                       btnNew=document.getElementById(pageCtrlBaseStr+"btnnew");
                       gvoc=document.getElementById(pageCtrlStroc +"GV_IdeaGrid");
                       gvtotal = document.getElementById(pageCtrlBaseStr + "gvtotal");
                       hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
                }
                
   
   
               
  function fnothergrid()
   {
            var strerrmsg="";
            fnElements()

            if(grdOthercharge.value=="-1")
            strerrmsg+="OtherCharges \n";

            if((txt_Amount.value)=="")
            strerrmsg+="Amount \n";

            if(strerrmsg!="")
            {
            alert("Enter Valid Data for.\n" +strerrmsg);
            return false;
            }
            else
            return true;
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
  
        function fncustomerAssign(result)
        {
       fnElements();
            var strCustomerid= result.split(":");
            hid_customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
            txt_CustomerID = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
            txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
            hid_customerid.value=strCustomerid[0];
            txt_Customer.value=strCustomerid[1];
            fncustomerselected();
        }

        function fncustomerselected()
        {
            fnclearCtrl();
            fnElements();
            if (gv_ID!=null)
            {  
                if (gv_ID.rows.length > 1)
                {
                     postBackHiddenField(ctrlBasestr+"hid_SessionClear");
                    hid_customerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
                    txt_CustomerID = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
                }   
                else
                {
                    hid_customerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
                    txt_CustomerID = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
                }
            }
            hid_customerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value; 
            postBackHiddenField(ctrlBasestr+"hid_SessionClear");
            fnclearCtrl();
        }
        
        
        
         function fnclearCtrl()
            {
                fnGetGridElements();
                txtPartnumber.value="";
                txtItem.value="";
                txtItemId.value="0";
                txtRate.value="";
                txtQty.value="";
                txtuom.value="";
                txtuomid.value="0";
                txtAmount.value="";
             //   txtUOMScale.value="0";
                txt_CR.value="0";
                txt_IDisPer.value="";
                txt_SaleRate.value="";
                txt_CDisPer.value="";
            }

                
                
                
                
          function fnvalidate()
       
           { 
           
              var strerrmsg="";
              if(fnRestrictSplChars()==false)
              return false;
                    fnElements();
                     
                    if(trimAll(txtDate.value)=="") 
                    strerrmsg+="Date\n";
                    
                    if(trimAll(txt_CustomerID.value)=="")
                    strerrmsg+="Customer\n";

                    if(trimAll(hid_Date.value)!="" && trimAll(txtDate.value)!="" ) 
                    if(fnCompareDt(txtDate.value,hid_Date.value)==1)
                    strerrmsg+="Proforma Invoice Date should be Less than or Equal to Current Date\n";
                    else
                    {
                    var strErrdt=fnChkFinDate(txtDate.value,"Proforma Invoice");
                    if(strErrdt!="1")
                    strerrmsg +=strErrdt;
                    }
                        
                        
                    if(gv_ID==null)
                    strerrmsg+="Item Details\n";
                    if (gv_ID!=null)
                    {  
                    if (gv_ID.rows.length<=1)
                    strerrmsg+="Item Details\n";
                    } 

                         
                    var tc= txtRemarks.value.length
                    if(tc>1000) 
                     strerrmsg+="Enter Remarks length with in 1000 Characters";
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
                                ModeFlag=true;
                                ModeF=1;
                                strparam = fnconcat("ProformaInvoiceID" , OleDbTypeBigInt  ,0,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hidpyear.value,1);
                                strparam += fnconcat("No" , OleDbTypeBigInt  , 0,1);
                                strparam += fnconcat("Date" , OleDbTypeDBDate  , txtDate.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txtReference.value,1);      
                                strparam += fnconcat("CustomerID" , OleDbTypeBigInt , txt_CustomerID.value,1);
                                strparam += fnconcat("TotalQuantity" , OleDbTypeCurrency ,"totqty",1);
                                strparam += fnconcat("TotalAmount" , OleDbTypeCurrency ,"totamt",1);                                
                                strparam += fnconcat("TotalOtherAmount" , OleDbTypeCurrency ,"tototheramt",1);
                                strparam += fnconcat("GrandTotalAmount" , OleDbTypeCurrency ,"totgrandamt",1);                                
                                strparam += fnconcat("CustomerReference" , OleDbTypeVarChar  ,txtCustRef.value,1);
                                strparam += fnconcat("Validity" , OleDbTypeVarChar  ,txtValidity.value,1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txtRemarks.value),1);                                
                                strparam += fnconcat("CreatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                                strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger  ,"empid",1);
                                strparam += fnconcat("UpdatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                                strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeInteger  ,"empid",0);
                                return strparam + "^" + hidSessionId.value;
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
                                 ModeFlag=true;
                                 ModeF=1;
                                strparam = fnconcat("ProformaInvoiceID" , OleDbTypeBigInt  ,hidpb.value,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hidpyear.value,1);
                                strparam += fnconcat("No" , OleDbTypeBigInt  , 0,1);
                                strparam += fnconcat("Date" , OleDbTypeDBDate  , txtDate.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txtReference.value,1);   
                            
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger , txt_CustomerID.value,1);
                                strparam += fnconcat("TotalQuantity" , OleDbTypeCurrency ,"totqty",1);
                                strparam += fnconcat("TotalAmount" , OleDbTypeCurrency ,"totamt",1);                                
                                strparam += fnconcat("TotalOtherAmount" , OleDbTypeCurrency ,"tototheramt",1);
                                strparam += fnconcat("GrandTotalAmount" , OleDbTypeCurrency ,"totgrandamt",1);                                
                                strparam += fnconcat("CustomerReference" , OleDbTypeVarChar  ,txtCustRef.value,1);
                                strparam += fnconcat("Validity" , OleDbTypeVarChar  ,txtValidity.value,1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txtRemarks.value),1);                                
                                strparam += fnconcat("CreatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                                strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger  ,"empid",1);
                                strparam += fnconcat("UpdatedOn" , OleDbTypeDBDate  ,"CDATE",1);
                                strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeInteger  ,"empid",0);
                                return strparam + "^" + txtPINVNO.value + "^" + hidSessionId.value;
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
                               strparam = fnconcat("ProformaInvoiceID" , OleDbTypeBigInt  ,hidpb.value,0);
                               return strparam + "^" + txtPINVNO.value + "^" + hidSessionId.value;
                               break;
                              
                         case "Search":
                                  return "../Search/Search2005.aspx?tgnm=sr_proformainvoice_Old";
                               break;
                               
                                                       
                         case "Report":
                                  window.open("../Reports/RP_ProformaInvoiceReg.aspx");
                                  //window.open("../Reports/RP_ProformaInvoiceReg_Old.aspx");
                               break;
                             
                        case "print":
                               //window.open("../Reports/RP_ProformaInvoices.aspx?ProformaInvoiceID="+hidpb.value);
                               window.open("../Reports/RP_ProformaInvoices_Old.aspx?ProformaInvoiceID="+hidpb.value);
                               break;

                      case "clear":
                          return hidSessionId.value;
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
 
            
            
            
            function fnGeneral()
            {
              fnload(1);   
              fnElements();            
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
                fnDisErr("Proforma Invoice : "+result, 1, "Insertion", "Inserted" ,lblMsg );
                else
                fnDisErr("Proforma Invoice ",result, "Insertion", "Inserted" ,lblMsg );
            }
            else
            {
                if(result.indexOf(":")!="-1")
                {
                    var dcid = new Array();
                    dcid= result.split(":");
                    txtPINVNO=document.getElementById(pageCtrlBaseStr+"txtPINVNO");  
                    if(fnIsValidNumber(dcid[1])==true)
                    {
                        txtPINVNO.value = dcid[1]
                        hidpb=document.getElementById(pageCtrlBaseStr+"hidpb");
                        hidpb.value =  dcid[0];
                        lblMsg.innerHTML ="<b>New  Proforma Invoice :"+ dcid[1]+ " </b>  Successfully Saved."
                        fnclear();
                        fnAddctrlSetting();
                    }
                    else
                    {
                        lblMsg.innerText=result;
                        divadd.style.display ="table-cell";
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
                fnDisErr("Proforma Invoice", result, "Updation", "Updated",lblMsg  );
                fnusrctrl_moddelBlock();
            }
            else
            {
                if(result=="1")
                {
                    fnDisErr("Proforma Invoice", result, "Updation", "Updated",lblMsg  );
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
                fnDelDisErr("Proforma Invoice", result, "Deletion", "Deleted",lblMsg);
                else
                fnDelErr("Proforma Invoice",lblMsg);
            }
             
        
          function fnclear()
                 {   
                  fnElements();
                  
                  
                   if(ModeFlag==false) 
                        {
                        txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
                        txt_Customer.value="";
                        txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_lstitems");
                        txt_CustomerID.value="";
                        txt_Customer.disabled=false;
                        txt_CustomerID.disabled=false;
                        txtReference.value="";
                        txtCustRef.value="";
                        txtValidity.value="";
                        txtRemarks.value="";
                        txtDate.value=hid_Date.value; 
                        var divaadd=document.getElementById("divadd");
                        divadd.style.display ="table-cell";
                       postBackHiddenField(ctrlBasestr+"hid_SessionClear");
                     // ModeFlag=true;
                        }
                    if(ModeFlag==true) 
                    {
                    txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
                    txt_Customer.disabled = true;
                    txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_lstitems");
                    txt_CustomerID.disabled = true;
                    btnSearch.style.display="none";
                    btnNew.style.display="none";
//                    txtReference.value="";
//                    txtCustRef.value="";
//                    txtValidity.value="";
//                    txtRemarks.value="";
                    //hidpb.value="";
                    hidcustomerid.value="";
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
                    txtPINVNO.value="";
                    txtDate.value=hid_Date.value;
                    txtReference.value="";
                    txtCustRef.value="";
                    txtValidity.value="";
                    txtRemarks.value="";
                    txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
                    txt_Customer.value="";
                    txt_Customer.disabled=false;
                    txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
                    txt_CustomerID.value="";
                    document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").disabled=false;
                    document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").disabled=false;
                    btnSearch.style.display="table-cell";
                    btnNew.style.display="table-cell";
                    postBackHiddenField(ctrlBasestr+"hid_SessionClear");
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
                    var grdOthercharge1 =document.getElementById( pageCtrlBaseStr + "grdOthercharge");
                    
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
                   
                   if (btnOtherGridUpdate!=null)
                    btnOtherGridUpdate.disabled = true;
                    
          
                    
                    btn_Item.style.display="none";
                    fnusctrl_Clear();
                  var si_mode=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode");      
                  si_mode="0";
               
                    if( ModeF!=1)
                    {
                         
                    }
                      
                    
                }
 
 
 
 
              
             
             

                 
                