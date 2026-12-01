// JScript File
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr2=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
  var ctrlBasestr2=masterctrl +"_" + contentholder+"_" ;
  var ctrlSecondstr2=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
  var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     
    
  var txtPartnumber;
  var txtItem;
  var ddPOItem;
  var txtItemId;
  var txtRate;
  var txtQty;
  var txtuom;
  var txtuomid;
  var txtAmount;
  var txtPOID;
  var lblMsg;
  var SelItem; 
  var txt_ChangeIndex;     
  var txt_EnterableQty;
  var hidqtyoverridable;
  var txt_PONO;
  var txtCurrentQty;

 function fnOpenPopUp()
     {
        //   window.open("../Test/GN_POSearch.aspx");
             window.open("../Search/GN_POSearch_UsrCtrl.aspx?tgnm=sr_PurchaseOrder");
    }
 function fnElements()
         {
                    txt_PONO=document.getElementById(Gridctrlstr+"txt_PONO");
                    txtPOID=document.getElementById(Gridctrlstr+"txt_POID");
                    ddPOItem=document.getElementById(Gridctrlstr+"dd_POItem_PODetailId");
                    txtPartnumber=document.getElementById(Gridctrlstr+"txt_Partnumber");
                    //txtItem=document.getElementById(ctrlstr2+"txt_Item");
                    txtItemId=document.getElementById(Gridctrlstr+"txt_ItemId");
                    txtRate=document.getElementById(Gridctrlstr+"txt_Rate");
                    txtQty=document.getElementById(Gridctrlstr+"txt_Qty");
                    txtuom=document.getElementById(Gridctrlstr+"txt_uom");
                    txtuomid=document.getElementById(Gridctrlstr+"txt_uomid");
                    txtAmount=document.getElementById(Gridctrlstr+"txt_Amount");
                    txt_EnterableQty=document.getElementById(Gridctrlstr+"txt_EnterableQty");
                    txt_ChangeIndex=document.getElementById(ctrlSecondstr2+"txtChangeIndex");
                    hidqtyoverridable=document.getElementById(PagectrlBasestr+"hidqtyoverridable");
                    txtCurrentQty=document.getElementById(Gridctrlstr+"txt_CurrentQty");
          }
          
        
         function fnGridValidate()
            {
         
                     var strerrmsg="";
                     fnElements();
                    
                                    
                     if(trimAll(txtPartnumber.value)=="") 
                        strerrmsg+="Part Number\n";
                        
                     if(ddPOItem.value=="-1")
                        strerrmsg+="Item\n";
                        
                     if(trimAll(txtRate.value)=="") 
                        strerrmsg+="Rate\n";
                        
                   
                                     
//                     if(trimAll(txtQty.value)=="") 
//                        strerrmsg+="Qty\n";
//                         if(parseFloat(txtQty.value)==0) 
//                        strerrmsg+="Qty must be greater than zero\n";
//              
                      if(parseFloat(txtQty.value)==0) 
                        strerrmsg+="Qty must be greater than zero\n";
               
               
//               if (hidqtyoverridable.value == "0")
//               {
//                       if(parseFloat(txtQty.value)>0)
//                        {
//                         if(parseFloat(txtCurrentQty.value)!=0)
//                           if(parseFloat(txtQty.value)< parseFloat(txtCurrentQty.value))
//                             strerrmsg+="Qty Should be Greater Than or Equal "+ txtCurrentQty.value;
//                        }
//     
//                }
//                if (hidqtyoverridable.value == "0")
//                    {    
//                        if(trimAll(txtQty.value)!="" && txt_EnterableQty.value!="") 
//                            {
//                                if (parseFloat(txtQty.value) > parseFloat(txt_EnterableQty.value))
//                                {
//                                strerrmsg+="Qty Cannot be greater than " + txt_EnterableQty.value + " \n";
//                                txtQty.value = "0";
//                                }       
//                            
//                            }                    
//                    }
     
                        
                     if(trimAll(txtuom.value)=="0") 
                        strerrmsg+="UOM\n";
                    
                     if(trimAll(txtAmount.value)=="") 
                       strerrmsg+="Amount\n";

                
                   
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                        return true;
            }
        
        
        function fnChange()
        {
        
           var strerrmsg="";
           fnElements();
      
              if(trimAll(txtRate.value)=="") 
                        strerrmsg+="Rate\n";
                    else if(parseFloat(txtRate.value)!=0)
                       if(!fn2Decimal(txtRate.value))
                        strerrmsg+="Rate - 9999999.99 \n";
                         if(trimAll(txtRate.value)<=0) 
                        strerrmsg+="Rate\n";
                    
                    if(trimAll(txtQty.value)=="") 
                        strerrmsg+="Qty\n";
                        
//                    if (hidqtyoverridable.value == "0")
//                    {    
//                        if(trimAll(txtQty.value)!="" && txt_EnterableQty.value!="") 
//                            {
//                                if (parseFloat(txtQty.value) > parseFloat(txt_EnterableQty.value))
//                                {
//                                strerrmsg+="Qty Cannot be greater than " + txt_EnterableQty.value + " \n";
//                                txtQty.value = "0";
//                                }       
//                            
//                            }                    
//                    }
//                       
//                        
//                    else if(parseFloat(txtQty.value)!=0)
//                      if(!fn2Decimal(txtQty.value))
//                        strerrmsg+="Qty - 9999999.99 \n";
//                              if(trimAll(txtQty.value)<=0) 
//                        strerrmsg+="Qty\n";
                        
                        
                       // if(trimAll(strerrmsg)=="")
                           txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
                             if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                           else
                        return true;
        }
        
         
      
    function RequestHandlerload() 
                {
                
                  Sys.WebForms.PageRequestManager.getInstance().add_endRequest(fnpageload);
                } 
            
            function fnpageload()
                {
                      var ctrl_mode=document.getElementById(ctrlBasestr2 + "AMDVC_" +"ctrlmode");
                      var  strck=ctrl_mode.value;
                       if(strck=="1")
                        { 
                        var divaadd=document.getElementById("divadd");
                        divadd.style.display ="none";
                  
                        var divamod=document.getElementById("divmoddel");
                        divamod.style.display="table-cell";
                        }
                        strck="0";
                }
            
       
            
                function postBackHiddenField(hiddenFieldID) {
                alert("tset");
               var hiddenField = $get(hiddenFieldID);
               if (hiddenField) {
                
                hiddenField.value = (new Date()).getTime();
                __doPostBack(hiddenFieldID,'');
               
                
           }
         }
                
               
                
                 
                 function fnSelectItem(selIndex)
                   {                       
                        
                       fnElements();
                        txt_ChangeIndex.value=selIndex;
                                                //if(trimAll(txtPOID.value)=="")
                        if(selIndex==1)
                        {
                         if(trimAll(txt_PONO.value)=="")
                            {  
                                alert("Enter PO Number");
                                return false;
                            }
                    
                         }
                         
                         if(selIndex==2)
                         {
                           if(trimAll(txtPOID.value)=="")
                            {  
                                alert("Enter PO Number");
                                return false;
                            }
                            if(ddPOItem.value=="-1")
                            {  
                                alert("Select an Item");
                                return false;
                            }
                    
                         }
                       if(selIndex==3)
                         {
                          if(trimAll(txtPartnumber.value)=="")
                            {  
                                alert("Enter Part Number");
                                return false;
                            }
                    
                         } 
                          postBackHiddenField(ctrlSecondstr2 + 'HiddenSecondLevel');
                 }
