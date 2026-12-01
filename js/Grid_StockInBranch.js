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
  var txtStockInBID;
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
  var txt_CostPrice;
  var txtAmount;
 function fnOpenPopUp()
     {
            txt_Date=document.getElementById(ctrlBasestr+"txtreqdt");
            if(trimAll(txt_Date.value)=="")
            {
                alert("Enter Valid StockInward Date");
                return false;
            }
          
        window.open("../Search/GN_StockIn_Branch.aspx?DtNm=SessSTB&DetailFieldNm=SessSTBID&chkRQ=0&ModIndex=1&Dt="+txt_Date.value);
     }
 function fnGetGridElements()
         {
   
     txtPartnumber = document.getElementById(PageGridCtrl + "txt_Partnumber");
     txtItem = document.getElementById(PageGridCtrl + "txt_Item");
     txtItemId = document.getElementById(PageGridCtrl + "txt_Itemid");
     txtStockInBID = document.getElementById(PageGridCtrl + "txt_StockInBID");
     txtQty = document.getElementById(PageGridCtrl + "txt_Qty");
     txtuom = document.getElementById(PageGridCtrl + "txt_uom");
     txtuomid = document.getElementById(PageGridCtrl + "txt_uomid");
     txt_CostPrice = document.getElementById(PageGridCtrl + "txt_CostPrice");
     txtAmount = document.getElementById(PageGridCtrl + "txt_Amount");
     txtUOMScale = document.getElementById(PageGridCtrl + "txt_UOMScale");
     txtDelFlg = document.getElementById(PageGridCtrl + "txt_DelFlg");
     gv_ID = document.getElementById(pageCtrlStr + "GV_IdeaGrid");

 }

         function fnGridValidate()
            {
            
            
        
                     var strerrmsg="";
                     fnGetGridElements();
                     fnGridBtnCtrl(false, pageCtrlStr);
                                 
                     if(trimAll(txtPartnumber.value)=="") 
                        strerrmsg+="Part Number\n";
             
                     if(trimAll(txtItem.value)=="") 
                        strerrmsg+="Item\n";
               
                   
                     if(trimAll(txtQty.value)=="") 
                       strerrmsg+="Qty\n";
        
//                     if(trimAll(txt_CostPrice.value)=="") 
//                            strerrmsg+="CostPrice\n";
//                    
//                     if(parseFloat(txt_CostPrice.value)==0) 
//                        strerrmsg+="CostPrice must be greater than zero\n";
                    
                        
                    if(parseFloat(txtQty.value)==0) 
                        strerrmsg+="Qty must be greater than zero\n";
                       
                    if(strerrmsg!="")
                        {
                            //txtPartnumber.focus();
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            fnGridBtnCtrl(true, pageCtrlStr);
                            return false;
                        }
                    else
                    {
                        return true;
                        
                        }
            }
        
        
        function fnChange()
        {
        
                var strerrmsg="";
                fnGetGridElements();

                if(trimAll(txtQty.value)=="" || parseFloat(txtQty.value)==0) 
                strerrmsg+="Qty\n";
                
//                if(trimAll(txt_CostPrice.value)=="") 
//                txt_CostPrice.value="0";

                if(parseFloat(txtQty.value)!=0)
                txtQty.value=custRound(txtQty.value,txtUOMScale.value);
                txtQty.focus(); 
                
//                txtAmount.value =parseFloat(txt_CostPrice.value) * parseFloat(txtQty.value);
//                txt_CostPrice.value=custRound(txt_CostPrice.value,RatePrecision);
                txtAmount.value=custRound(txtAmount.value,RatePrecision);
                
                fnreplacezero(txtQty);
                //fnreplacezero(txt_CostPrice);
                fnreplacezero(txtAmount);
                
                
                if(strerrmsg!="")
                {
                alert("Enter Valid Data for.\n" +strerrmsg);
                return false;
                }
                else
                {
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
                 
////                 function fnSelectItem()
////                   {
////                   
////                      fnGetGridElements();
////                      if(trimAll(txtPartnumber.value)=="")
////                        {  
////                            alert("Enter Part Number");
////                            return false;
////                        }
////             
////                        postBackHiddenField(GridCtrlStr+'HiddenSecondLevel'); 
////                    
////                        
////                  }



                  function fnSelectItem()
                   {
               
               
               
               
                        fnElements();
                        fnGetGridElements();
                        
                        if(trimAll(txtPartnumber.value)=="")
                        {  
                            alert("Enter Part Number");
                            return false;
                        }
                        
                        var Itemcode = new Array();
                        var strtxt=txtPartnumber.value;
                        Itemcode = strtxt.split(",");
                        if (ietmcode.length > 1)
                            { 
                        txtPartnumber.value = Itemcode[0];    

                        var strParam="";
                        strParam =fnconcat("itemcode" , OleDbTypeVarChar  ,Itemcode[0],1);
                        strParam +=fnconcat("BranchID" , OleDbTypeInteger, "BranchID",1);
                        strParam +=fnconcat("CustomerID" , OleDbTypeInteger ,txt_CustomerID.value,1);
                        strParam +=fnconcat("Date" , OleDbTypeDBDate  ,txtDate.value,0);
                        fnCallWS("STINBranch",strParam,"fn_GetItemData","fn_RetItemDet")
                        
                        }
                  }
                  