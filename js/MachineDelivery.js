//// JScript File
 
 var strService="MachineDeliveryService";
   var masterctrl="IdeatecTransaction";
   var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var GridCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
  var PageGridCtrl=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_";          
 
  var txt_OupassNo;
  var txt_Date;
  var hid_year;
  var hid_mdid;
  var cbo_DelvType;
  var txt_Reference;
  var lblMsg;
  var gv_ID;
  var btnitem;
  var hid_Customerid;
  var txt_VehicleNo;
  var txt_Remarks;
  var txtjobid;
  var ModeF="";
  var btn_item;
  var txt_Customer;
  var hid_Date;
  var txt_Customerid;
  var btnSearch;
  var btnNew;
  
 function fnOpenPopUp()
     {
     
           fnElements();
             var strerrmsg="";
             
           if(trimAll(txt_Date.value)=="")
               strerrmsg+="PurReceipt Date\n";
               
            if(trimAll(txt_Customerid.value)=="")
               strerrmsg+="Customer\n";
     
            
           if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
            else
            {
                    
      
            //&pkfieldnm=IA01__MDDetailID&Dt="+txt_Date.value    &dtfieldnm=MDDetailID
             var  cbo_DelvType=document.getElementById(pageCtrlBaseStr+"cboDelvType");
               //window.open("../Search/GN_MacDelJobSearch.aspx?DtNm=SessMacDel&DetailFieldNm=SessMacDelID&chkRQ=0&ModIndex=1&Dt="+txt_Date.value);
                //window.open("../Search/GN_SalesInvoiceJobSearch.aspx?dtnm=SessSI&tgnm=sr_SalesInvoice_JOB&dtfieldnm=ID&pkfieldnm=IA00__JobID&uomscale=IA06__Scale&IsVat=" + IsVat + "&Date=" + txtDate.value + "&taxid=" + cboTax.value + "&servicetaxpercent=" + hidservicetaxpercent.value + "&servicetaxyesno=" + hidservicetaxyesno.value);
               if (cbo_DelvType.value==1)
                   window.open("../Search/GN_MacDelJobSearch.aspx?dtnm=SessMacDel&tgnm=sr_MachineDel&dtfieldnm=MDDetailID&pkfieldnm=IA05__JobID&Dt="+txt_Date.value+"&customerid="+txt_Customerid.value+"&GUID="+hidSessionId.value);
               else
                   window.open("../Search/GN_MacDelJobSearch.aspx?dtnm=SessMacDel&tgnm=sr_MachineDelReturn&dtfieldnm=MDDetailID&pkfieldnm=IA05__JobID&Dt=" + txt_Date.value + "&customerid=" + txt_Customerid.value + "&GUID=" + hidSessionId.value);
               }
              
     }

    function fnservice()
           {    
                return strService;
           }
            function fnElements()
                {    
                    txt_OupassNo=document.getElementById(pageCtrlBaseStr+"txtOupassNo");    
                    txt_Date=document.getElementById(pageCtrlBaseStr+"txtreqdt");
                    hid_year=document.getElementById(pageCtrlBaseStr+"hidyear");
                    hid_mdid=document.getElementById(pageCtrlBaseStr+"hidmdid");
                    cbo_DelvType=document.getElementById(pageCtrlBaseStr+"cboDelvType");
                    txt_Reference=document.getElementById(pageCtrlBaseStr+"txtReference");
                    hid_Customerid=document.getElementById(pageCtrlBaseStr+"hidCustomerid");
                    txt_VehicleNo=document.getElementById(pageCtrlBaseStr+"txtVehicleNo");
                    txt_Remarks=document.getElementById(pageCtrlBaseStr+"txtRemarks");
                    gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                    txtjobid=document.getElementById(pageCtrlBaseStr+"txt_jobid");
                    btn_item=document.getElementById(PageGridCtrl+"btn_item");
                    txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
                    txt_Customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
                    hid_Date=document.getElementById(pageCtrlBaseStr+"hidDate");
                    btnSearch=document.getElementById(pageCtrlBaseStr+"btnSearch");
                 //   btnNew=document.getElementById(pageCtrlBaseStr+"btnnew");
                    hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
                }
          function fnvalidate()
       
           { 
              var strerrmsg="";
                   if(fnRestrictSplChars()==false)
                  return false;
                  
                    fnElements();
                    if(trimAll(txt_Date.value)=="") 
                        strerrmsg+="Date\n"; 
                        
                        
                    if(trimAll(hid_Date.value)!="" && trimAll(txt_Date.value)!="" ) 
                    if(fnCompareDt(txt_Date.value,hid_Date.value)==1)
                    strerrmsg+="Machine Delivery Date should be Less than or Equal to Current Date\n";
                    else
                    {
                    var strErrdt=fnChkFinDate(txt_Date.value,"Machine Delivery");
                    if(strErrdt!="1")
                    strerrmsg +=strErrdt;
                    }
                        
                        
                        
                    if(trimAll(txt_Customer.value)=="") 
                        strerrmsg+="Customer Name\n";
                        
                    if(trimAll(cbo_DelvType.value)=="-1") 
                       strerrmsg+="Delivery Type\n";
                       
//                   if(trimAll(txt_VehicleNo.value)=="") 
//                    strerrmsg+="Vehicle No\n";
                    
                    if(gv_ID.rows.length<=1 || gv_ID==null )
                       strerrmsg+="Machine Delivery Details \n";
                   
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
                
         
                 fnElements();
                      
                 var strparam="";
                 
                  switch(methodType)
                      {
                          case "insert":
                           if(updateChecking()==true)
                          {
                                ModeFlag=true;
                                 ModeF=1;
                                strparam = fnconcat("MachineDeliveryID" , OleDbTypeBigInt,0,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
                                strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger , txt_Customerid.value,1);
                               
                                strparam += fnconcat("Type" , OleDbTypeInteger,cbo_DelvType.value,1);
                                strparam += fnconcat("VehicleNo" , OleDbTypeVarChar ,txt_VehicleNo.value,1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar ,txt_Remarks.value,1);
                                strparam += fnconcat("CreatedOn" , OleDbTypeDBDate,"CDATE" ,1);
                                strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger ,"EID",0);
                               
                                return strparam + "^" + hidSessionId.value;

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
                                 ModeF=1;
                                strparam = fnconcat("MachineDeliveryID" , OleDbTypeBigInt,hid_mdid.value,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  , hid_year.value,1);
                                strparam += fnconcat("Date" , OleDbTypeDBDate  , txt_Date.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger , txt_Customerid.value,1);
                              
                                strparam += fnconcat("Type" , OleDbTypeInteger,cbo_DelvType.value,1);
                                strparam += fnconcat("VehicleNo" , OleDbTypeVarChar ,txt_VehicleNo.value,1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar ,txt_Remarks.value,1);
                                strparam += fnconcat("UpdatedOn" , OleDbTypeDBDate ,"CDATE",1);
                                strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeInteger,"EID",0);
                        
                                return strparam + "^" + txt_OupassNo.value + "^" + hidSessionId.value;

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
                              strparam = fnconcat("MachineDeliveryID" , OleDbTypeBigInt  ,hid_mdid.value,0);
                              return strparam + "^" + txt_OupassNo.value + "^" + hidSessionId.value;

                               break;
                              
                        case "Search":
                                return "../Search/Search2005.aspx?tgnm=sr_MachineDelivery";
                               break;
                        case "Report":
                             window.open("../Reports/RP_MachineDeliveryReg.aspx");
                              break;
                        case "print":
                               window.open("../Reports/RP_MachineDelivery.aspx?MachineDeliveryID="+hid_mdid.value);
                               break;
                      case "clear":
                          return hidSessionId.value;
                          break;
                      }
        
            }
            
            
            
              function updateChecking()
            {
              fnGetGridElements();
              if(trimAll(txtMachine.value)=="")
              return true;
              else
              return false;
            }


            
            function fnGeneral()
            {
        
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
                fnDisErr("Spare Issue Details:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                else
                fnDisErr("Spare Issue Details:",result, "Insertion", "Inserted" ,lblMsg );
            }
            else
            {
                if(result.indexOf(":")!="-1")
                {
                    var mdsnoid= result.split(":");
                    if(fnIsValidNumber(mdsnoid[1])==true)
                    {
                        txt_OupassNo=document.getElementById(pageCtrlBaseStr+"txtOupassNo");   
                        txt_OupassNo.value = mdsnoid[1];
                        hid_mdid=document.getElementById(pageCtrlBaseStr+"hidmdid");
                        hid_mdid.value =  mdsnoid[0];
                        lblMsg.innerHTML ="<b>New Machine Delivery Details :"+ mdsnoid[1]+ " </b>  Successfully Saved."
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
                fnDisErr("Machine Delivery Details", result, "Updation", "Updated",lblMsg  );
                fnusrctrl_moddelBlock();
            }
            else
            {
                if(result=="1")
                {
                    fnDisErr("Machine Delivery Details", result, "Updation", "Updated",lblMsg  );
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
                 lblMsg=document.getElementById("lblmsg");
                 fnDelDisErr("Machine Delivery Details", result, "Deletion", "Deleted",lblMsg  );

          }

   



  function fnclear()
           {    
      
      
                   fnElements();
                   
                      if(ModeF=="")
                        {
                            txt_OupassNo.value="";
                            document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").disabled=false;
                            document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_lstitems").disabled=false;
                            document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").disabled=false;
                            txt_Customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
                            txt_Customerid.value="";
                            cbo_DelvType.disabled=false;
                            hid_mdid.value="0";
                          //  hid_year.value="";
                            txt_Reference.value="";
                            txt_Remarks.value="";
                            hid_Customerid.value="0";
                            txt_Customer.value="";
                            txt_VehicleNo.value="";
                            cbo_DelvType.value="1";
                            btnSearch.style.display="table-cell";
                            txt_Date.value=hid_Date.value;
                            //btnNew.style.display="table-cell";
                            postBackHiddenField(pageCtrlBaseStr+"Hid_Deltype");
                            return;
 
                        }
                    
                  ModeF="";
                    
                    
                    
                    
                    
                    if(ModeFlag==false) 
                        {
                   document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").disabled=false;
                   document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").disabled=false;
                   document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_lstitems").disabled=false;
                   txt_Customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
                   txt_Customerid.value="";
                   cbo_DelvType.disabled=false;
                   txt_Date.value="";
                //   hid_year.value="";
                   txt_Reference.value="";
                   hid_Customerid.value="0";
                   txt_Remarks.value="";
                   txt_Customer.value="";
                   hid_mdid.value="0";
                   txt_VehicleNo.value="";
                   cbo_DelvType.value="1";
                   hid_Customerid.value="0";
                   var divaadd=document.getElementById("divadd");
                   divadd.style.display ="table-cell";
                   txt_Date.value=hid_Date.value;
                //  ModeFlag=true;
                }
             
              if(ModeFlag==true) 
              {
                 document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").disabled=true;        
                 document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_lstitems").disabled=true;
                 document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value ="";
                 cbo_DelvType.disabled=true; 
                 btnSearch.style.display="none";
                 txt_Date.value=hid_Date.value;
               //  btnNew.style.display="none";      
                        
            }
              
                 var  GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
                 if(GridBtnAdd!=null)
                 GridBtnAdd.style.display="none";
                 
                 var GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
                 if(GridBtnUpdate!=null)
                 GridBtnUpdate.style.display="none";
                 
                 var GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
                 if(GridBtnClear!=null)
                 GridBtnClear.style.display="none";
                    
                    
                    btn_item.style.display="none";
                    
                    for(i=0;i<gv_ID.rows.length;i++)
                    {
                        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
                        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
                    }
                    
                    gv_ID.disabled=true;
                    fnusctrl_Clear();
                  var si_mode=document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode");      
                  si_mode="0";
               
                    if( ModeF!=1)
                    {
                     //  fnAddctrlSetting();
                   
                  
                    }
                      
                    
                }

   
                
     
  
   function fndeltype()
                {
                  
                   hid_customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
               //    postBackHiddenField(pageCtrlBaseStr+"Hid_Deltype");
               postBackHiddenField(pageCtrlBaseStr+"Hid_Deltypechange");
              }




  
   function fnCustomerSearch(flag)
  {
     if(flag==1)
     window.open("../General/GN_CustomerPopup.aspx?pathflag=1"); 
     if(flag==2)
     window.open("../Masters/Customer.aspx?popup=1"); 
     if(flag==3)
     window.open("../Masters/Item.aspx?popup=1"); 
  }
  
  function fncustomerAssign(result)
  {
    var strCustomerid= result.split(":");
    hid_customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
    txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
    hid_customerid.value=strCustomerid[0];
    txt_Customer.value=strCustomerid[1];
    fncustomerselected();
  }
  
  
  function fncustomerselected()
{
    fnElements();
    fnclearCtrl();
   
       
    if (gv_ID!=null)
   {  
        if (gv_ID.rows.length > 1)
        {
                    postBackHiddenField(pageCtrlBaseStr+"Hid_Deltype");
                    hid_customerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
           
        }   
        else
        {
            hid_customerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
        }
    
   }
   hid_customerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value; 
   postBackHiddenField(pageCtrlBaseStr+"Hid_Deltype");
   
   document.getElementById(PageGridCtrl+"txt_JobNo_txtsearch").value="";
   document.getElementById(PageGridCtrl+"txt_JobNo_id").value="";
   fnclearCtrl();
}
   
          
           
  function fnvalidatepartnumber()
      {
       
       
       
       fnElements();
       fnGetGridElements();        
         
            
     var strerrmsg = "";
     
      if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
      {
        strerrmsg+="Customer\n";       
      }
      
       if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
        {
            document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
        }
        return false;
    }
    else
    {       
        txt_Param=document.getElementById(PageGridCtrl+"txt_JobNo_webfnparam");
        txt_Customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
        cbo_DelvType=document.getElementById(pageCtrlBaseStr+"cboDelvType");
        txt_Param.value="," + txt_Customerid.value +","+ hid_mdid.value+","+ cbo_DelvType.value;
        return true;
    }
   }
      
      
       function fnclearCtrl()
            {
                fnGetGridElements();
                txtMachine.value="";
                txtMachineid.value="";
                txtMRNNo.value="";
                txtMRNDate.value="";
                txtInvNo.value="";
                txtSerialNo.value="";
            }