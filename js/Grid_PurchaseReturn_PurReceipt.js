// JScript File
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_" ;
  var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
     
  var txtPartnumber;
  var txtItem;
  var ddPurReceiptItemPurReceiptDetailId;
  var txtItemId;
  var txtRate;
  var txtQty;
  var txtuom;
  var txtuomid;
  var txtAmount;
  var txtPurchaseReceiptID;
  var lblMsg;
  var SelItem; 
  var txt_ChangeIndex;     


 function fnGetGridElements()
         {
          
                    txtPurchaseReceiptID=document.getElementById(ctrlstr+"txt_PurchaseReceiptID");
                    ddPurReceiptItemPurReceiptDetailId=document.getElementById(ctrlstr+"dd_PurReceiptItem_PurReceiptDetailId");
                    txtPartnumber=document.getElementById(ctrlstr+"txt_Partnumber");
                    txtItem=document.getElementById(ctrlstr+"txt_Item");
                    txtItemId=document.getElementById(ctrlstr+"txt_ItemId");
                    txtRate=document.getElementById(ctrlstr+"txt_Rate");
                    txtQty=document.getElementById(ctrlstr+"txt_Qty");
                    txtuom=document.getElementById(ctrlstr+"txt_uom");
                    txtuomid=document.getElementById(ctrlstr+"txt_uomid");
                    txtAmount=document.getElementById(ctrlstr+"txt_Amount");
                    txt_ChangeIndex=document.getElementById(ctrlSecondstr+"txtChangeIndex");
          }
          
          
         function fnGridValidate()
            {
         
                     var strerrmsg="";
                     fnGetGridElements();
                    
                                    
                     if(trimAll(txtPartnumber.value)=="") 
                        strerrmsg+="Part Number\n";
                        
                     if(trimAll(txtItem.value)=="") 
                        strerrmsg+="Item\n";
                        
                     if(trimAll(txtRate.value)=="") 
                        strerrmsg+="Rate\n";
                        
                     if(trimAll(txtQty.value)=="") 
                        strerrmsg+="Qty\n";
                        
                     if(trimAll(ddUOM.value)=="0") 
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
           fnGetGridElements();
      
              if(trimAll(txtRate.value)=="") 
                        strerrmsg+="Rate\n";
                    else if(parseFloat(txtRate.value)!=0)
                       if(!fn2Decimal(txtRate.value))
                        strerrmsg+="Rate - 9999999.99 \n";
                    
                    if(trimAll(txtQty.value)=="") 
                        strerrmsg+="Qty\n";
                    else if(parseFloat(txtQty.value)!=0)
                      if(!fn2Decimal(txtQty.value))
                        strerrmsg+="Qty - 9999999.99 \n";
                        
                        if(trimAll(strerrmsg)=="")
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
                      var ctrl_mode=document.getElementById(ctrlBasestr + "AMDVC_" +"ctrlmode");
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
               
               var hiddenField = $get(hiddenFieldID);
               if (hiddenField) {
                hiddenField.value = (new Date()).getTime();
                __doPostBack(hiddenFieldID,'');
           }
         }
                
                 
                 function fnSelectItem(selIndex)
                   {
                   
                       fnGetGridElements();
                        txt_ChangeIndex.value=selIndex;
                                                
                        if(selIndex==1)
                        {
                         if(trimAll(txtPurchaseReceiptID.value)=="")
                            {  
                                alert("Enter DC Purchase Number");
                                return false;
                            }
                    
                         }
                         
                         if(selIndex==2)
                         {
                           if(trimAll(txtPurchaseReceiptID.value)=="")
                            {  
                                alert("Enter DC Purchase Number");
                                return false;
                            }
                            if(ddPurReceiptItemPurReceiptDetailId.value=="-1")
                            {  
                                alert("Select an Item");
                                return false;
                            }
                    
                         }
                          postBackHiddenField('IdeatecTransaction$Content$THIRDLEVEL$HiddenSecondLevel');
                 }

