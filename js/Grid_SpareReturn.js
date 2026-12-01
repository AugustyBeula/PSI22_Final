// JScript File

var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var GridCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
  var PageGridCtrl=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_";          
  var txtPartnumber;
  var txtItem;
  var txtItemId;
  var txtSpareRtnDetailID;
  var txtQty;
  var txtuom;
  var txtuomid;
  var lblMsg;
  var gv_ID;
  var txtQtyReceive;
  var txtDelFlg;
  var Hid_PopUp;
  var txt_Date;
  var txtUOMScale;
  var txtPartnumberid;
 function fnOpenPopUp()
 {
     fnElements();
            txt_Date=document.getElementById(ctrlBasestr+"txtreqdt");
            if(trimAll(txt_Date.value)=="")
            {
                alert("Enter Valid StockInward Date");
                return false;
            }
          
            window.open("../Search/GN_SpareRtnItemSearch.aspx?DtNm=SessSpareRtn&DetailFieldNm=SessSpareRtnID&chkRQ=0&ModIndex=1&Dt=" + txt_Date.value + "&GUID=" + hidSessionId.value);
     }
     
     
    
 function fnGetGridElements()
         {
     
                    txtPartnumber=document.getElementById(PageGridCtrl+"txt_PartNumber_txtsearch");
                    txtPartnumberid=document.getElementById(PageGridCtrl+"txt_PartNumber_id");
                    txtItem=document.getElementById(PageGridCtrl+"txt_Item");
                    txtItemId=document.getElementById(PageGridCtrl+"txt_Itemid");
                    txtSpareRtnDetailID=document.getElementById(PageGridCtrl+"txt_SpareRtnDetailID");
                    
                    txtQty=document.getElementById(PageGridCtrl+"txt_Qty");
                    txtuom=document.getElementById(PageGridCtrl+"txt_uom");
                    txtuomid=document.getElementById(PageGridCtrl+"txt_uomid");
                    
                    txtUOMScale=document.getElementById(PageGridCtrl+"txt_UOMScale");
                    txtDelFlg=document.getElementById(PageGridCtrl+"txt_DelFlg");
                    gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                  
                    
               
            
          }
         function fnGridValidate()
            {
            
           
                     var strerrmsg="";
                     fnGetGridElements();
                     fnGridBtnCtrl(false, pageCtrlStr);
                     fnreplacezero(txtQty);
                                 
                     if(trimAll(txtPartnumber.value)=="") 
                        strerrmsg+="Part Number\n";
             
                      if(trimAll(txtPartnumber.value)!="")  
                      if(trimAll(txtPartnumberid.value)=="") 
                        strerrmsg+="Part Number\n";
             
                     if(trimAll(txtItem.value)=="") 
                        strerrmsg+="Item\n";
               
                   
                     if(trimAll(txtQty.value)=="") 
                        strerrmsg+="Qty\n";
        
                    if(parseFloat(txtQty.value)!=0)         
                    if(parseFloat(txtQty.value)==0) 
                        strerrmsg+="Qty must be greater than zero\n";
                       
                     var lblMsg=document.getElementById("lblmsg");
                     lblMsg.innerText="";
                     
                       
                    if(strerrmsg!="")
                        {
                             fnreplacezero(txtQty);
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            fnGridBtnCtrl(true, pageCtrlStr);
                            return false;
                        }
                    else
                    {
                        fnreplacezero(txtQty);
                       if(fnIsValidNumber(txtQty.value)==false)
                        txtQty.value="";
                        return true;
                        
                        }
            }
        
        
        function fnChange()
        {
        
               var strerrmsg="";
               fnGetGridElements();
           
            
                  if(trimAll(txtQty.value)=="") 
                     strerrmsg+="Qty\n";  
      
                     if(trimAll(txtQty.value)!="") 
                     if(trimAll(txtQty.value)==0) 
                      strerrmsg+="Qty must be greater than zero\n";  
                        else if(parseFloat(txtQty.value)!=0)
                     txtQty.value=custRound(txtQty.value,txtUOMScale.value);
                     txtQty.focus(); 
       
                        
                      //  if(trimAll(strerrmsg)=="")
                        //   txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
                             if(strerrmsg!="")
                        {
                              fnreplacezero(txtQty);
                              alert("Enter Valid Data for.\n" +strerrmsg);
                              return false;
                        }
                           else
                           {
                                fnreplacezero(txtQty);
                                return true;
                            }
        }
        
 
            
//           function postBackHiddenField(hiddenFieldID)
//                     {
//            
//                           var hiddenField = $get(hiddenFieldID);
//                           if (hiddenField) {
//                                                hiddenField.value = (new Date()).getTime();
//                                                __doPostBack(hiddenFieldID,'');
//                                            }
//                             
//                                     }
                 
                 function fnSelectItem()
                   {
                   
                      fnGetGridElements();
                      if(trimAll(txtPartnumber.value)=="")
                        {  
                            alert("Enter Part Number");
                            return false;
                        }
             
                     //   postBackHiddenField(GridCtrlStr+'HiddenSecondLevel'); 
                        var Itemcode = new Array();
                        var strtxt=txtPartnumber.value;
                        Itemcode = strtxt.split(",");
                        txtPartnumber.value = Itemcode[0];    

                        var strParam="";
                        strParam =fnconcat("itemcode" , OleDbTypeVarChar  ,Itemcode[0],0);
                        fnCallWS("SpareReturnService",strParam,"fn_GetItemData","fn_RetItemDet")
                        
                  }
                  
                  
                  
              function fn_RetItemDet(result)
            {
                  
                fnGetGridElements();
                var stritemdet = result;
                var stritems = stritemdet.split("^");
  
                 if (stritems.length !=0)
                    {
 
                            txtItem.value = stritems[0];
                            txtItemId.value = stritems[1];
                            txtQty.value = stritems[2];
                            txtuom.value = stritems[3];
                            txtuomid.value=stritems[4];
                            txtUOMScale.value = stritems[5];
                            txtQty.value=custRound(txtQty.value,txtUOMScale.value);
                            fnreplacezero(txtQty);
              
                    }
                    
            }
                  
                  
                  
       function fnvalidatepartnumber()
      {
       fnElements();
       fnGetGridElements();        
         
                                 
     var strerrmsg = "";
//     
//      if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
//      {
//        strerrmsg+="Customer\n";       
//      }
//      
       if (strerrmsg != "")
       {
         alert("Enter following details\n" + strerrmsg);
//        if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
//        document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
        return false;
       }
       else
       {       
        return true;
       }
      
      }
     
                  
                  
                  
      function fnclearCtrl()
      {
        fnGetGridElements();        
        txtItem.value="";
        txtQty.value="";
        txtuom.value="";
      }
      
      
      
          
          