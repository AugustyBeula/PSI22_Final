// JScript File
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_" ;
  var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
  var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
  var txtPartnumber;
  var txtItem;
  var txtItem_Id;
  var ddItemDetailId;
  var txtItemId;
  var txtRate;
  var txtQty;
  var txtuom;
  var txtuomid;
  var txtAmount;
  var txtID;
  var lblMsg;
  var SelItem; 
  var txt_ChangeIndex;     
  var txtNO;
  var txt_Uomscale;
 var txttaxpercent;
 var txttaxid;
 var txtDelFlg;
 var txt_CR;
 var txtDetailId;
 var txtNOid;
 var ddItemDetailIdid;
 
 var txt_Packing;
  var txt_SerialNoType;
  var txt_SerialNoName;
  var HidAllowedSoQty;
  var HidSoPack;
  var hid_RowEdit;
  var hidShowAllItems;
  var HidSerialFlag;
  var chkShowAllBatch;
  var HidSoQty;
  var HidSoScale;
  var HidItemID;
  var HidSODetailID;
  var HidSNoSessionAdd;
  var HidSNoType;
  var HidSerialType;
  
 var txtPOID;
 var txtBaseRate;
 var txtBaseQty;
 var txtBaseUom;
 var txtBaseUomId;
 var txt_Baseuomscale;
 var txt_RefNo;
 
 var HidPartNumber;
    var txt_ClassificationID;
 
 function fnGetGridElements()
         {

            txt_RefNo=document.getElementById(Gridctrlstr+"txt_RefNo"); 
            txtNO = document.getElementById(Gridctrlstr + "txt_NO_txtsearch");
            txtNOid = document.getElementById(Gridctrlstr + "txt_NO_id");
            txtID = document.getElementById(Gridctrlstr + "txt_ID");
            ddItemDetailId=document.getElementById(Gridctrlstr+"dd_Item_DetailId_txtsearch");
            ddItemDetailIdid=document.getElementById(Gridctrlstr+"dd_Item_DetailId_id");
            txtDetailId=document.getElementById(Gridctrlstr+"txt_DetailId");

            //   txtPartnumber=document.getElementById(Gridctrlstr+"txt_Partnumber");
            txtItemId = document.getElementById(Gridctrlstr + "txt_Itemid");
            txtRate=document.getElementById(Gridctrlstr+"txt_Rate");
            txtQty=document.getElementById(Gridctrlstr+"txt_Qty");
            txtuom=document.getElementById(Gridctrlstr+"txt_uom");
            txtuomid=document.getElementById(Gridctrlstr+"txt_uomid");
            txtAmount=document.getElementById(Gridctrlstr+"txt_Amount");
            txt_ChangeIndex=document.getElementById(ctrlSecondstr+"txtChangeIndex");
            txt_Uomscale=document.getElementById(Gridctrlstr+"txt_Uomscale");
            txttaxpercent=document.getElementById(Gridctrlstr+"txt_taxpercent");
            txttaxid=document.getElementById(Gridctrlstr+"txt_taxid");
            txtitem=document.getElementById(Gridctrlstr+"txt_Item_txtsearch");
            txtItem_Id=document.getElementById(Gridctrlstr+"txt_Item_id");
            
            txthsnid=document.getElementById(Gridctrlstr+"txt_CommodityID");
            txthsn=document.getElementById(Gridctrlstr+"txt_HSN");
            
            txtDelFlg=document.getElementById(Gridctrlstr+"txt_DelFlg");
            txt_CR=document.getElementById(Gridctrlstr+"txt_CR");

            txtBaseRate=document.getElementById(Gridctrlstr+"txt_BaseRate");
            txtBaseQty=document.getElementById(Gridctrlstr+"txt_BaseQty");
            txtBaseUom=document.getElementById(Gridctrlstr+"txt_BaseUom");
            txtBaseUomId=document.getElementById(Gridctrlstr+"txt_BaseUomId");
            txt_Baseuomscale=document.getElementById(Gridctrlstr+"txt_Baseuomscale");
            //    txtPODetailID=document.getElementById(Gridctrlstr+"txt_PODetailID");
            //  txtPOID=document.getElementById(Gridctrlstr+"txt_POID");
            txt_Packing=document.getElementById(Gridctrlstr+"txt_Packing");
            txt_SerialNoType=document.getElementById(Gridctrlstr+"txt_SerialNoType");
            txt_SerialNoName=document.getElementById(Gridctrlstr+"txt_SerialNoName");
            HidAllowedSoQty=document.getElementById(ctrlBasestr+"HidAllowedSoQty");
            HidSoPack=document.getElementById(ctrlBasestr+"HidSoPack");
            hid_RowEdit=document.getElementById(ctrlBasestr+"hid_RowEdit");
            hidShowAllItems=document.getElementById(ctrlBasestr+"hidShowAllItems");
            HidSerialFlag=document.getElementById(ctrlBasestr+"HidSerialFlag");
            HidSoScale=document.getElementById(ctrlBasestr+"HidSoScale");
            HidSoQty=document.getElementById(ctrlBasestr+"HidSoQty");
            HidItemID=document.getElementById(ctrlBasestr+"HidItemID");
            chkShowAllBatch=document.getElementById(ctrlBasestr+"chkShowAllBatch");
            HidSODetailID=document.getElementById(ctrlBasestr+"HidSODetailID");
            HidSNoSessionAdd=document.getElementById(ctrlBasestr+"HidSNoSessionAdd");
            HidSNoType=document.getElementById(ctrlBasestr+"HidSNoType");
            HidSerialType=document.getElementById(ctrlBasestr+"HidSerialType");
            txt_ClassificationID = document.getElementById(Gridctrlstr+ "txt_ClassificationID");
            HidPartNumber=document.getElementById(ctrlBasestr+"HidPartNumber"); 
          }
          
          
 function fnGridValidate()
    {
        var strerrmsg="";
        fnElements();
        fnGetGridElements();
        fnGridBtnCtrl(false, pageCtrlStr);
          
        lblMsg=document.getElementById("lblmsg");
        lblMsg.innerText ="";
    
        var txtSerialNoQty="0.00";
        var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
    
        if(fnRestrictSplChars()==false)
            return false;
        
        if(trimAll(txtNOid.value)=="")
          strerrmsg+="No\n"; 
                  
         if(trimAll(ddItemDetailId.value)=="") 
            strerrmsg+="Part Number\n";
         
         if(trimAll(ddItemDetailId.value)!="")    
         if(trimAll(ddItemDetailIdid.value)=="")
             strerrmsg+="Part Number\n";  
            
         if(trimAll(txtRate.value)=="") 
            strerrmsg+="Rate\n";
            
         if(trimAll(txtQty.value)=="") 
            strerrmsg+="Qty\n";
        
         if(trimAll(txtAmount.value)=="") 
           strerrmsg+="Amount\n";
         
         if(trimAll(txtRate.value)!="")  
          if(parseFloat(txtRate.value)==0) 
           strerrmsg+="Rate must be greater then zero\n"; 
           
         if((txt_Packing.value=="" || txt_Packing.value=="0") && (txt_SerialNoType.value!="0"))
                strerrmsg+="pkg\n";
         
         if(trimAll(txtQty.value)!="") 
          if(parseFloat(txtQty.value)==0) 
            strerrmsg+="Qty must be greater then zero\n";
          
         if(parseFloat(hidMultiUomController.value)==1) 
          {
            if(trimAll(txtBaseQty.value)=="")
               strerrmsg+="BaseQty\n";
               
            if(trimAll(txtBaseQty.value)!="") 
              if(parseFloat(txtBaseQty.value)==0) 
                strerrmsg+="BaseQty must be greater then zero\n"; 
            
            if(trimAll(txtBaseRate.value)=="")
               strerrmsg+="BaseRate\n";
               
            if(trimAll(txtBaseRate.value)!="") 
              if(parseFloat(txtBaseRate.value)==0) 
                strerrmsg+="BaseRate must be greater then zero\n";
          }
          
           if(txt_SerialNoType.value!="0")
        if(trimAll(HidSerialFlag.value)!="1")
            strerrmsg+="Serial Number details\n";
          
    if ((grdSerialNo!= null) && (txt_SerialNoType.value!="0"))
    {
        
        if (parseFloat(txtQty.value) != parseFloat(HidAllowedSoQty.value))
        {
            strerrmsg+="Qty must be match with SerialNo Qty\n";
        }
        
        for(inti=0;inti<=grdSerialNo.rows.length-2;inti++)
        {
            if((inti + 2) < 10)
                strPrefix = "grdSerialNo_ctl0";
            else
                strPrefix="grdSerialNo_ctl";
                
            txtSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtSerialNo"); 
            txt_SnoQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtQuantity");
            UsrCtrlSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_txtsearch");
            UsrCtrlSerialNoID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_id");
            txtSerialNoQty=parseFloat(txtSerialNoQty)+parseFloat(txt_SnoQty.value);
    
            if(trimAll(UsrCtrlSerialNoID.value)=="")
                    strerrmsg+= "SerialNo should not be Empty \n";
                    
            if(trimAll(txt_SnoQty.value)=="")
                    strerrmsg+= "Quantity should not be Empty \n";
                    
            if (strerrmsg != "")
            {
                alert("Enter Valid Data for \n"+ strerrmsg);
                fnGridBtnCtrl(true, pageCtrlStr);
                return false;
            }
        }
    }
        
//    if(trimAll(hid_RowEdit.value)!="0")
//    { 
        if(trimAll(txt_SerialNoType.value)!="0")
        {
            if (parseFloat(txtQty.value) != parseFloat(HidAllowedSoQty.value))
               strerrmsg+="Qty must be match with SerialNo Qty\n";
        
//            if(trimAll(txt_SerialNoType.value)=="2")
//            { 
                if(parseFloat(txt_Packing.value)!=parseFloat(HidSoPack.value))
                    strerrmsg+="Pkg must be match with SerialNo Pkg\n"; 
//            }
        }
//    }
          
         fnreplacezero(txtAmount);
         fnreplacezero(txtRate);
         fnreplacezero(txtQty); 
         var lblMsg=document.getElementById("lblmsg");
         lblMsg.innerText="";
          
        if(trimAll(txt_Packing.value)=="")
            txt_Packing.value=0;
        if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                fnGridBtnCtrl(true, pageCtrlStr);
                return false;
            }
        else
            HidSerialFlag.value="";
            hid_RowEdit.value = "0";
            fnTruncateDecimal(txtAmount);
            fnTruncateDecimal(txtRate);
            fnTruncateDecimal(txtQty);
            txtQty.value=custRound(txtQty.value,txt_Uomscale.value);
            txtRate.value=custRound(txtRate.value,RatePrecision);
            txtAmount.value=custRound(txtAmount.value,RatePrecision);
            HidAllowedSoQty.value ="";
            HidSerialFlag.value ="" ;            
            return true;
    }

        
        function fnChange(flag)
        {
       
               var strerrmsg="";
               fnGetGridElements();
           
             if(trimAll(txtRate.value)=="") 
                    txtRate.value="0.00"
                    
              if(flag=="1")
              {
              if(trimAll(txtRate.value)=="") 
                       txtRate.value="";
                   
                    else if(parseFloat(txtRate.value)!=0)
                     txtRate.value=custRound(txtRate.value,RatePrecision);
                     txt_CR.value="3";
                  
               if(trimAll(txtRate.value)==0) 
                      strerrmsg+="Rate must be greater then zero\n";  
                      
               }
               if(flag=="2")
               {     
                   
                   if(trimAll(txtQty.value)=="") 
                     strerrmsg+="Qty\n";  
                   
                    if(txtBaseUomId.value!=txtuomid.value)
                      {   
                        txtBaseQty.value=0;
                        txtBaseRate.value=custRound(txtBaseRate.value,RatePrecision);
                      }
                   else
                      {
                        txtBaseRate.value=custRound(txtRate.value,RatePrecision);
                        txtBaseQty.value=custRound(txtQty.value,txt_Baseuomscale.value);
                      }
                      
                      //txtQty.value="";  //shan
                 //  if(trimAll(txtQty.value)==0) 
                   //   strerrmsg+="Qty must be greater then zero\n";  
                //   if(trimAll(txtQty.value)=="" || parseFloat(txtQty.value)!=0) 
                  //   txtQty.value=custRound(txtQty.value,txtUOMScale.value);
                   
                }
                if(trimAll(txtQty.value)=="") 
                    txtQty.value="0.00"    
                if(fnIsValidNumber(txtQty.value)==false)
                {
                    txtQty.value="";
                    txtAmount.value="";
                    return false;
                }   
                
                
                if(fnIsValidNumber(txtRate.value)==false)
                {
                    txtRate.value="";
                    txtAmount.value="";
                    return false;
                }
                           
                if(parseFloat(txtQty.value)!=0)
                     txtQty.value=custRound(txtQty.value,txt_Uomscale.value);
                
                if(parseFloat(txtBaseQty.value)!=0)
                     txtBaseQty.value=custRound(txtBaseQty.value,txt_Baseuomscale.value);     
                
                if(trimAll(strerrmsg)=="")
                    txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
                
//                if(flag=="3")
//                  {
//                   if(txtBaseUomId.value!=txtuomid.value)
//                     {   
////                         if(txtBaseQty.value !=0)
////                          {
//                            txtBaseRate.value=txtAmount.value/txtBaseQty.value;
//                            txtBaseRate.value=custRound(txtBaseRate.value,RatePrecision);
////                          }
////                         else
////                          {
////                            txtBaseRate.value="0";
////                            
////                          }  
//                        }
//                    else
//                        {
//                           txtBaseRate.value=custRound(txtRate.value,RatePrecision);
//                           txtBaseQty.value=custRound(txtQty.value,txt_Uomscale.value);
//                        }
//                   }
                   
                if(txtBaseUomId.value!=txtuomid.value)
                  {   
                     if(txtBaseQty.value !=0)
                      {
                        txtBaseRate.value=txtAmount.value/txtBaseQty.value;
                        txtBaseRate.value=custRound(txtBaseRate.value,RatePrecision);
                        txtBaseQty.value=custRound(txtBaseQty.value,txt_Baseuomscale.value);
                      }
                     else
                      {
                        txtBaseRate.value=custRound(txtBaseRate.value,RatePrecision);
                        txtBaseQty.value="0";
                      }  
                    }
                 else
                    {
                       txtBaseRate.value=custRound(txtRate.value,RatePrecision);
                       txtBaseQty.value=custRound(txtQty.value,txt_Uomscale.value);
                    }
                    
                txtRate.value=custRound(txtRate.value,RatePrecision);
                txtBaseRate.value=custRound(txtBaseRate.value,RatePrecision);
                txtAmount.value=custRound(txtAmount.value,RatePrecision);
                    
                fnreplacezero(txtAmount);
                fnreplacezero(txtRate);
                fnreplacezero(txtBaseRate);
                fnreplacezero(txtQty);
                fnreplacezero(txtBaseQty);      
                txtQty.value=custRound(txtQty.value,txt_Uomscale.value);
                    
                    
                    if(strerrmsg!="")
                        {
                            txtRate.value=custRound(txtRate.value,RatePrecision);
                            txtBaseRate.value=custRound(txtBaseRate.value,RatePrecision);
                            txtAmount.value=custRound(txtAmount.value,RatePrecision);
                            txtQty.value=custRound(txtQty.value,txt_Uomscale.value);
                            txtBaseQty.value=custRound(txtBaseQty.value,txt_Baseuomscale.value);
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                             ctrlColor();
                            if(fnIsValidNumber(txtAmount.value)==false)
                            txtAmount.value="";
 
                fnreplacezero(txtAmount);
                fnreplacezero(txtRate);
                fnreplacezero(txtQty); 
                return true;
        }
        
        
        
//        function fnChange()
//        {
//        
//           var strerrmsg="";
//           fnGetGridElements();
//      
//              if(trimAll(txtRate.value)=="") 
//                        strerrmsg+="Rate\n";
// 
//                    
//                    if(trimAll(txtQty.value)=="") 
//                        strerrmsg+="Qty\n";
//                        
//                   else if(parseFloat(txtQty.value)!=0)
//                     txtQty.value=custRound(txtQty.value,txt_Uomscale.value);
//                     txtQty.focus(); 
// 
//                        
//                        if(trimAll(strerrmsg)=="")
//                           txtAmount.value=parseFloat(txtRate.value) * parseFloat(txtQty.value);
//                           
//                       
//                       
//                fnreplacezero(txtAmount);
//                fnreplacezero(txtRate);
//                fnreplacezero(txtQty);
//               
//                       
//                        
//                 
//                  if(trimAll(strerrmsg)=="")
//                        {
//                        
//                              txtRate.value=custRound(txtRate.value,RatePrecision);
//                              txtQty.value=custRound(txtQty.value,txt_Uomscale.value);
//                              txtAmount.value=  parseFloat(txtRate.value) * parseFloat(txtQty.value);
//                              txtAmount.value=custRound(txtAmount.value,RatePrecision);
//                        }
//                              
//                           
//                           
//                             if(strerrmsg!="")
//                        {
//                            alert("Enter Valid Data for.\n" +strerrmsg);
//                            return false;
//                        }
//                           else
//                        return true;
//        }
//        
 
                
                 
                 function fnSelectItem(selIndex)
                   {
                        fnGetGridElements();
                        txt_ChangeIndex.value=selIndex;
                                                
                        if(selIndex==1)
                        {
                         if(trimAll(txtNO.value)=="")
                            {  
                                alert("Enter  Number");
                                return false;
                            }
                      //    ddItemDetailId.focus();
                      //   postBackHiddenField(ctrlSecondstr+'HiddenSecondLevel');
                         }
                         
                         if(selIndex==2)
                         {
                           if(trimAll(txtNO.value)=="")
                            {  
                                alert("Enter Number");
                                return false;
                            }
                            if(ddItemDetailId.value=="-1")
                            {  
                                alert("Select an Item");
                                return false;
                            }
//Nathan                            
                    
//                                var PONOID = txtNO.value;
//                                var PONOIDCode=PONOID.split("/")
//                                txtNO.value=PONOIDCode[0]; 
//Nathan                            
                    
                        fnElements();
                        var Itemcode = new Array();
                        var strtxt=ddItemDetailId.value;
                        Itemcode = strtxt.split(",");
                        if (Itemcode.length > 1) {
                            ddItemDetailId.value = Itemcode[0];

                            // txtDetailId.value = Itemcode[1];  
                            //   ddItemDetailId.value= Itemcode[1];   
                            var strParam = "";
                            if (cbo_Against.value == 2) {
                                // strParam =fnconcat("PurchaseReceiptDetailId" , OleDbTypeInteger,Itemcode[1],1);
                                strParam = fnconcat("PurchaseReceiptDetailId", OleDbTypeInteger, ddItemDetailIdid.value, 1);
                                strParam += fnconcat("PurchaseReturnid", OleDbTypeInteger, hid_pr.value, 0);
                                fnCallWS("PurchaseReturnService", strParam, "fn_GetReceiptData", "fn_RetReceiptDet")
                            }
                            else if (cbo_Against.value == 1) {
                                //Itemcode[1]
                                strParam = fnconcat("DCPurchaseBillDetailID", OleDbTypeInteger, ddItemDetailIdid.value, 1);
                                strParam += fnconcat("PurchaseReturnid", OleDbTypeInteger, hid_pr.value, 0);
                                fnCallWS("PurchaseReturnService", strParam, "fn_GetDCBillData", "fn_RetDCBillItemDet")
                            }
                        }
                           //  postBackHiddenField(ctrlSecondstr+'HiddenSecondLevel');
                 }
                 
                  if(selIndex==3)
                         {
                           if(trimAll(txtNO.value)=="")
                            {  
                                alert("Enter Number");
                                return false;
                            }
                            if(ddItemDetailId.value=="-1")
                            {  
                                alert("Select an Item");
                                return false;
                            }
                  
                    
                        fnElements();
                        var Itemcode = new Array();
                        var strtxt=txtitem.value;
                        Itemcode = strtxt.split(",");
                        if (Itemcode.length > 1) {
                            ddItemDetailId.value = Itemcode[1];
                            txtitem.value = Itemcode[0];
                            ddItemDetailIdid.value = txtItem_Id.value;
                            // txtDetailId.value = Itemcode[1];  
                            //   ddItemDetailId.value= Itemcode[1];   
                            var strParam = "";
                            if (cbo_Against.value == 2) {
                                // strParam =fnconcat("PurchaseReceiptDetailId" , OleDbTypeInteger,Itemcode[1],1);
                                strParam = fnconcat("PurchaseReceiptDetailId", OleDbTypeInteger, txtItem_Id.value, 1);

                                strParam += fnconcat("PurchaseReturnid", OleDbTypeInteger, hid_pr.value, 0);
                                fnCallWS("PurchaseReturnService", strParam, "fn_GetReceiptData", "fn_RetReceiptDet")
                            }
                            else if (cbo_Against.value == 1) {
                                //Itemcode[1]
                                strParam = fnconcat("DCPurchaseBillDetailID", OleDbTypeInteger, txtItem_Id.value, 1);
                                strParam += fnconcat("PurchaseReturnid", OleDbTypeInteger, hid_pr.value, 0);
                                fnCallWS("PurchaseReturnService", strParam, "fn_GetDCBillData", "fn_RetDCBillItemDet")
                            }
                        }
                           //  postBackHiddenField(ctrlSecondstr+'HiddenSecondLevel');
                 }
                     }



 function fn_RetReceiptDet(result)
            {

                fnGetGridElements();
                var stritemdet = result;
                var stritems = stritemdet.split("^");
                //                var rateover = document.getElementById(ctrlBasestr+"hidreateoverride"); 
                //              
                //                 if (stritems.length !=0)
                //                    {
                //                        if(rateover.value=="0")
                //                        {       
                //                            txtRate.disabled=true;
                //                            txtRate.className="txtbox_bold";
                //                        } 

                fnTruncateDecimal(txtRate);
                txtitem.value = stritems[1]; 

                txtID.value = stritems[14];
                txtItemId.value = stritems[2];
                txtRate.value = stritems[3];
                txttaxid.value = stritems[4];
                txtuom.value = stritems[5];
                txtuomid.value = stritems[6];
                txtQty.value = stritems[7];
                txttaxpercent.value = stritems[8];
                //txtID.value = stritems[10];
                txt_Uomscale.value = stritems[11];
                txt_CR.value= stritems[12];
                txtAmount.value= stritems[13];
                txtDetailId.value = stritems[15];
                //  txtPOID.value = stritems[16];
                //   txtPODetailID.value = stritems[17];

                txtBaseUom.value = stritems[18];
                txtBaseUomId.value = stritems[17];
                txt_Baseuomscale.value = stritems[21];
                txt_RefNo.value = stritems[23];
                txtDelFlg.value = "0";

                if(txtBaseUomId.value!=txtuomid.value)
                {
                //                            txtBaseRate.value = stritems[20];
                    txtBaseQty.value = stritems[19];
                    txtBaseQty.disabled=false;
                }
                else
                {
                //                           txtBaseRate.value = stritems[3];
                    txtBaseQty.value = stritems[7];
                    txtBaseQty.disabled=true;
                }

                txtQty.value=custRound(txtQty.value,txt_Uomscale.value);
                txtRate.value=custRound(txtRate.value,RatePrecision);
                txtBaseQty.value=custRound(txtBaseQty.value,txt_Baseuomscale.value);
                var qt=txtQty.value;
                var rt=txtRate.value;
                var amt=parseFloat(rt)*parseFloat(qt)
                var bqt=txtBaseQty.value;
                if(parseFloat(bqt)>0)
                  var brt=(parseFloat(rt)*parseFloat(qt))/parseFloat(bqt)
                else  
                  var brt=0

                txtBaseRate.value=custRound(String(brt),RatePrecision);                            
                txtAmount.value=custRound(String(amt),RatePrecision);
                        
                txt_Packing.value=stritems[24];
                txt_SerialNoType.value=stritems[25];
                HidSerialType.value=stritems[25];
                txt_SerialNoName.value=stritems[26];
                txthsnid.value=stritems[27];
                txthsn.value=stritems[28];
                txt_ClassificationID.value=stritems[29];
                fnreplacezero(txtRate);
                fnreplacezero(txtQty);
                fnreplacezero(txtAmount);
                ctrlColor();
                ddItemDetailId.focus();
                //    }
            }



function fn_RetDCBillItemDet(result)
 { 
    fnGetGridElements();
    var stritemdet = result;
    var stritems = stritemdet.split("^");
    //                var rateover = document.getElementById(ctrlBasestr+"hidreateoverride"); 
    //                 if (stritems.length !=0)
    //                    {
    //                        if(rateover.value=="0")
    //                        {       
    //                            txtRate.disabled=true;
    //                            txtRate.className="txtbox_bold";
    //                        } 

    fnTruncateDecimal(txtRate);
    txtitem.value = stritems[1]; 
    txtItemId.value = stritems[2];
    txtID.value = stritems[15];
    txtRate.value = stritems[3];
    txttaxid.value = stritems[4];
    txtuom.value = stritems[5];
    txtuomid.value = stritems[6];
    txtQty.value = stritems[7];
    txttaxpercent.value = stritems[8];
    //txtID.value = stritems[10];
    txt_Uomscale.value = stritems[11];
    txt_CR.value= stritems[12];
    txtAmount.value= stritems[13];
    txtDetailId.value = stritems[15];
    txtID.value = stritems[14];

    txtBaseUom.value = stritems[18];
    txtBaseUomId.value = stritems[19];
    txt_Baseuomscale.value = stritems[21];
    txt_RefNo.value = stritems[23];
    txtDelFlg.value = "0";
    if(txtBaseUomId.value!=txtuomid.value)
     {
       txtBaseQty.value = stritems[20]; 
//       txtBaseRate.value = stritems[17];
       txtBaseQty.disabled=false;
     }
    else
      {
       txtBaseQty.value = stritems[7];
//       txtBaseRate.value = stritems[3]; 
       txtBaseQty.disabled=true;
      }
     //  txtPOID.value = stritems[16];
    //  txtPODetailID.value = stritems[17];
    txtQty.value=custRound(txtQty.value,txt_Uomscale.value);
    txtRate.value=custRound(txtRate.value,RatePrecision);
    txtBaseQty.value=custRound(txtBaseQty.value,txt_Baseuomscale.value);
     var qt=txtQty.value;
     var rt=txtRate.value;
     var amt=parseFloat(rt)*parseFloat(qt)
     var bqt=txtBaseQty.value;
     if(parseFloat(bqt)>0)
       var brt=(parseFloat(rt)*parseFloat(qt))/parseFloat(bqt)
     else  
       var brt=0
                              
    txtBaseRate.value=custRound(String(brt),RatePrecision);                            
    txtAmount.value=custRound(String(amt),RatePrecision);
      
    txt_Packing.value=stritems[24];
    txt_SerialNoType.value=stritems[25];
    txt_SerialNoName.value=stritems[26];
    txthsnid.value=stritems[27];
    txthsn.value=stritems[28];
    txt_ClassificationID.value=stritems[29];
    fnreplacezero(txtRate);
    fnreplacezero(txtQty);
    fnreplacezero(txtBaseRate);
    fnreplacezero(txtBaseQty);
    fnreplacezero(txtAmount);
    ctrlColor();
    ddItemDetailId.focus();

    //    }


    }



        function ctrlColor()
            {
                fnGetGridElements();
              //  var rateover = document.getElementById(pageCtrlStr+"hidreateoverride"); 
                if(txt_CR.value=="1" )
                {
                //shan    txtRate.className=ItemRateCtrl;
//                    if(rateover.value=="1")
//                        txtRate.disabled=false;
//                    else
//                        txtRate.disabled=true;
                }
                if(txt_CR.value=="3")
                {
                    txtRate.className=ChangedRateCtrl;
//                    if(rateover.value=="1")
//                        txtRate.disabled=false;
//                    else
//                        txtRate.disabled=true;
                }
                if(txt_CR.value=="2")
                {
                    txtRate.className=WithOutItemRateCtrl;
//                    if(rateover.value=="1")
//                        txtRate.disabled=false;
//                    else
//                        txtRate.disabled=true;
               }
            }
            
            
            
            
              function fncolorgrid()
            {
                fnGetGridElements();
                gv_ID=document.getElementById(ctrlstr+"GV_IdeaGrid");
                
                if (gv_ID!= null)
                {
                    for(i=0;i<gv_ID.rows.length;i++)
                    {            
                        if (gv_ID.rows[i].cells[23].innerText == "1")
                         //  gv_ID.rows(i).cells(10).className=CustomerRate;
                         gv_ID.rows[i].cells[9].className=ItemRate;
                         

                        if (gv_ID.rows[i].cells[23].innerText == "2")
                           //gv_ID.rows(i).cells(10).className=ItemRate;
                           gv_ID.rows[i].cells[9].className=WithOutItemRate;
                           

                        if (gv_ID.rows[i].cells[23].innerText == "3")
                           // gv_ID.rows(i).cells(10).className=WithOutItemRate;
                           gv_ID.rows[i].cells[9].className=ChangedRate;

                        if (gv_ID.rows[i].cells[23].innerText == "4")
                            gv_ID.rows[i].cells[9].className=ChangedRate ;
                    }
                    ctrlColor();
                    txtRate.style.cssClass="grid_color";
                }
            }
            

           function fnFormatGrid()
            {
                fnGetGridElements();
                var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
                var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
                 var hidGridFormatOC=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormatOC");
//                var gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
//                if(gv_ID!=null)
//                {
                if(trimAll(hid_GridFormat.value)!="")
                {
                var strData =hid_GridFormat.value  
                fnFormatIdeaGrid(ctrlstr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
                }
                
              if(trimAll(hidGridFormatOC.value)!="")
              {
                var strData =hidGridFormatOC.value //"4$C$0~5$U$1~8$C$1";
                fnFormatIdeaGrid(pageCtrlStroc+"GV_IdeaGrid",strData,2);
              }
               
                var hidActiveCtrlColorReQ=document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
                if(hidActiveCtrlColorReQ.value=="1")
                fn_SetCtrlColors();
                fncolorgrid();
                ctrlColor();
             if(ddItemDetailId.length==2)
                {
                fnSelectItem(2);
                }
                
                             
              //  }
          
                fnload(1);
//////                
//////                if(ddItemDetailId!=null)
//////                 if(ddItemDetailId.length==2)
//////                {
//////                fnSelectItem(2);
//////                ddItemDetailId.focus();
//////                }
  
                
            }
            
            
            
            
    function fnvalidatepartnumber()
        {            
            fnElements();
            fnGetGridElements();  
            var strerrmsg = "";

            if(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value == "")
            {
                strerrmsg+="Supplier\n";       
            }
            //Stockpoint selected before selecting purchasereturn no umai 20-dec-2014
            if(cbo_StockPoint.value == "-1")
               strerrmsg+="StockPoint\n";       

            if (strerrmsg != "")
            {
                alert("Enter following details\n" + strerrmsg);
                if(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value == "")
                document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").focus();
                return false;
            }
            else
            {
                txt_Param = document.getElementById(Gridctrlstr + "txt_NO_webfnparam");
                txt_Supplierid=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
                txt_Param.value="," + txt_Supplierid.value +","+ hid_pr.value +","+cbo_Against.value + ",'" + txt_Date.value + "'";
                return true;
            } 
        }
      
      
      
        
        function fnvalidatepartnumberCHK(selindex)
        {
         fnElements();
       fnGetGridElements();        
         
                                 
     var strerrmsg = "";
     
     if(selindex=="1")
     {
      if(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value == "")
      {
        strerrmsg+="Supplier\n";       
      }
      
      if (document.getElementById(Gridctrlstr + "txt_NO_id").value == "")
        {
            strerrmsg+="No\n";  
        }
      
       if (strerrmsg != "")
       {
        alert("Enter following details\n" + strerrmsg);
        
        
          if(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value == "")
        {
        document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").focus();
        }
        else
        {
        
              if (document.getElementById(Gridctrlstr + "txt_NO_id").value == "")
        {
            txtNO.value="";
            document.getElementById(Gridctrlstr + "txt_NO_txtsearch").focus();
        }
        }
      
        return false;
    }
    else
    {       
    
        txt_Param=document.getElementById(Gridctrlstr+"dd_Item_DetailId_webfnparam");
        txt_Supplierid=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
        txtNO = document.getElementById(Gridctrlstr + "txt_NO_txtsearch");
        cbo_Against=document.getElementById(pageCtrlBaseStr+"cboAgainst"); 
        txt_Param.value=",'" + txtNO.value +"',"+ txt_Supplierid.value +","+ hid_pr.value +","+ cbo_Against.value;
      
        return true;
   
    }
    }
    
    if(selindex=="2")
    {
    
      if(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value == "")
      {
        strerrmsg+="Supplier\n";       
      }
      
      if (document.getElementById(Gridctrlstr + "txt_NO_id").value == "")
        {
            strerrmsg+="No\n";  
        }
      
       if (strerrmsg != "")
       {
        alert("Enter following details\n" + strerrmsg);
        
        
          if(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value == "")
        {
        document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").focus();
        }
        else
        {
        
              if (document.getElementById(Gridctrlstr + "txt_NO_id").value == "")
        {
            txtNO.value="";
            document.getElementById(Gridctrlstr + "txt_NO_txtsearch").focus();
        }
        }
      
        return false;
    }
    else
    {       
    
        txt_Param=document.getElementById(Gridctrlstr+"txt_Item_webfnparam");
        txt_Supplierid=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
        txtNO = document.getElementById(Gridctrlstr + "txt_NO_txtsearch");
        cbo_Against=document.getElementById(pageCtrlBaseStr+"cboAgainst"); 
        txt_Param.value=",'" + txtNO.value +"',"+ txt_Supplierid.value +","+ hid_pr.value +","+ cbo_Against.value;
      
        return true;
   
    }
    }
  }
  
        
function fnSerialnoPopup()
{

    fnGetGridElements();
    fnElements();
//    fnvalidatepartnumberCHK();
    var strerrmsg = "";
    if(trimAll(txt_Packing.value)=="0")
        txt_Packing.value="";
        
    if(trimAll(txtQty.value)=="0")
        txtQty.value="";
        
    if(trimAll(txtQty.value)=="")
        strerrmsg+="Quantity \n";                   
  
    if(trimAll(txt_SerialNoType.value)=="0")
        strerrmsg+="This Item not valid for Serial No \n";
        
    if(trimAll(txt_SerialNoType.value)=="2")
        if(trimAll(txt_Packing.value)=="")
            strerrmsg+="PKG \n";

    if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        postBackHiddenField(ctrlBasestr+"hidSerialSessClear");
        return false;
    }
    else
    {
        HidSoQty.value="";
        HidSoPack.value="";
        HidSoScale.value="";
        HidItemID.value="";
        HidSODetailID.value="";        
        HidSoQty.value=txtQty.value;
        HidSoPack.value=txt_Packing.value;
        //HidSoScale.value=txtUOMScale.value;
        HidItemID.value=txtItemId.value;
        HidPartNumber.value=ddItemDetailId.value;
        
        if (trimAll(txtDetailId.value)=="")
        {
           HidSODetailID.value="0"
        }
        else
        {
            HidSODetailID.value=txtDetailId.value;
        }
        HidSNoType.value=txt_SerialNoType.value;
        HidSerialType.value=txt_SerialNoType.value;
        postBackHiddenField(ctrlBasestr+"HidSerialNo");
        return true;
    }
}
        
////function fnSeSNoItemValidation()
////{
////    fnGetGridElements();
////    var SaleOrderID="";
////    var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
////    for(inti=0;inti<=grdSerialNo.rows.length;inti++)
////    {
//////            txtParam=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_webfnparam");
////        
////        if((inti + 2) < 10)
////            strPrefix = "grdSerialNo_ctl0";
////        else
////            strPrefix="grdSerialNo_ctl";
////        
////        txtParam=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_webfnparam");
////////        txtParam.value =","+txtItemId.value + "," + txt_SerialNoType.value + "," + cbo_StockPoint.value + "," + chkShowAllBatch.checked + "," + txtDetailId.value;
////        txtParam.value =","+ txtItemId.value + "," + txt_SerialNoType.value + "," + cbo_StockPoint.value + "," + txtNOid.value;
////        
////    }
//////           fnCallWSParam("SearchList",txtItemId.value,"GetSerialNoItemID","fnSerialNo")
////}


function fnSeSNoItemValidation()
{
    fnElements();
    fnGetGridElements();
    var SaleOrderID="";
    var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
    for(inti=0;inti<=grdSerialNo.rows.length;inti++)
    {
//            txtParam=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_webfnparam");
        
        if((inti + 2) < 10)
            strPrefix = "grdSerialNo_ctl0";
        else
            strPrefix="grdSerialNo_ctl";
        
        txtParam=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_webfnparam");
////        txtParam.value =","+txtItemId.value + "," + txt_SerialNoType.value + "," + cbo_StockPoint.value + "," + chkShowAllBatch.checked + "," + txtDetailId.value;
        txtParam.value =","+ txtItemId.value + "," + txt_SerialNoType.value + "," + cbo_StockPoint.value + "," + txtNOid.value + "," + txtDetailId.value + "," + cbo_Against.value;
        
    }
//           fnCallWSParam("SearchList",txtItemId.value,"GetSerialNoItemID","fnSerialNo")
}
    
function fnSerialNoselected()
{
   
    var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
    var strerrmsg="";
    var txtSerialNo="";
    
    for(inti=0;inti<=grdSerialNo.rows.length-1;inti++)
    {
        if((inti + 2) < 10)
            strPrefix = "grdSerialNo_ctl0";
        else
            strPrefix="grdSerialNo_ctl";
        
        txtSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtSerialNo");
        UsrCtrlSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_txtsearch");
        UsrCtrlSerialNoID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_id");
        txtQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtQuantity");
        txtEHSerialID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtEHSerialID");
        txtHidQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_HidQuantity");
        var strQtySplit=UsrCtrlSerialNoID.value;
        
//        if(strQtySplit!="")
//        {
//            var strQty=strQtySplit.split(":");
//            
//            if(fnIsValidNumber(strQty[1])==true)
//            {
//            txtEHSerialID.value=strQty[0];
//            txtQty.value=strQty[1];
//            }
//        }
           if(strQtySplit!="")
              { 
                  var strQty=strQtySplit.split(":");

                  if(fnIsValidNumber(strQty[1])==true)
                  {
                       txtEHSerialID.value=strQty[0];
                       if (HidSerialType.value == "1")
                       {
                         txtQty.value=1;
                         txtHidQty.value=1;
                       }
                      else
                       {
                         txtQty.value=strQty[1];
                         txtHidQty.value=strQty[1];
                       }
                   }
               }
        txtSerialNo.value =UsrCtrlSerialNo.value;
    }
}
    
function fnSerialNochange()
{
}

function fnBatch()
{
}
    
function fnSnoAfterQty()
{
    fnGetGridElements();
    fnElements();
    txtQty.value=HidAllowedSoQty.value;
}

function fnPacking()
{
    fnGetGridElements();
    if(trimAll(txt_Packing.value)=="0")
        txt_Packing.value="";

    if(trimAll(txt_Packing.value)!="")
        txt_Packing.value=parseInt(txt_Packing.value);
}
    
function fnSnoAddClear()
{

    lblQtyErrMsg=document.getElementById(pageCtrlBaseStr+"lblQtyErrMsg");        
    lblQtyErrMsg.value ="";
    
    fnGetGridElements();
    var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
    
    pnlSerialNo=document.getElementById(pageCtrlBaseStr+"pnlSerialNo");
    pnlSerialNo.style.display="none";
    postBackHiddenField(ctrlBasestr+"HidSNoSessionClear");        
}

function fnSnoAdd() {
    
    fnGetGridElements();
    var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
    var strerrmsg="";
    var txtSerialNoQty="0.00";
    
    
    var intCountOffSNo="";
    if (grdSerialNo !=null && grdSerialNo.rows.length >0)
    {
        for(inti=0;inti<=grdSerialNo.rows.length-2;inti++)
        {
            if((inti + 2) < 10)
                strPrefix = "grdSerialNo_ctl0";
            else
                strPrefix="grdSerialNo_ctl";
                
            txtSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtSerialNo"); 
            txt_SnoQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtQuantity");
            txtSerialNoQty=parseFloat(txtSerialNoQty)+parseFloat(txt_SnoQty.value);
            
            UsrCtrlSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_txtsearch");
            UsrCtrlSerialNoID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_id");
            
            txt_SnoHidQuantity=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_HidQuantity");
            
    //        if(trimAll(txtSerialNo.value)=="")
    //                strerrmsg="SerialNo should not be Empty \n";
            
            if((trimAll(UsrCtrlSerialNoID.value)==""))
                strerrmsg="SerialNo should not be Empty \n";
                    
            if(trimAll(txt_SnoQty.value)=="")
                strerrmsg= strerrmsg + "Quantity should not be Empty \n";
                
            if(parseInt(UsrCtrlSerialNoID.value)>=1)
           if(txt_SerialNoType.value=="3")
            {
              if(trimAll(txt_SnoHidQuantity.value)!="" && trimAll(txt_SnoQty.value)!="")
               {
                   if(parseFloat(txt_SnoQty.value)>parseFloat(txt_SnoHidQuantity.value))
                   strerrmsg= strerrmsg + txtSerialNo.value+ " - Quantity should be Less then Batch Quantity ("+txt_SnoHidQuantity.value+ ")\n";
               }
            } 
                    
            if (strerrmsg != "")
            {
                HidSerialFlag.value="";
                alert("Enter Valid Data for \n"+ strerrmsg);
                postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd");
                return false;
            }
        }
        
        txt_Packing.value = grdSerialNo.rows.length -1; 
        HidSoPack.value=grdSerialNo.rows.length -1;
        HidSerialFlag.value="1";
    }
    else
    {
        txt_Packing.value = ""; 
        HidSoPack.value="";
        HidSerialFlag.value="";
    }
    txtQty.value = txtSerialNoQty;
//    txt_TransQty.value=txtSerialNoQty;
    //    fnChangeQtyRate(1);
    fnChange(2);
    postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd"); 
}    

function fnvalidateItemSelection()
{
    fnElements();
    fnGetGridElements();        
                
    var strerrmsg = "";
    if(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value == "")
    {
        strerrmsg+="Supplier\n";       
    }

    if (document.getElementById(Gridctrlstr + "txt_NO_id").value == "")
    {
        strerrmsg+="No\n";  
    }

    if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        if(document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id").value == "")
        {
            document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").focus();
        }
        else
        {
            if (document.getElementById(Gridctrlstr + "txt_NO_id").value == "")
            {
                txtNO.value="";
                document.getElementById(Gridctrlstr + "txt_NO_txtsearch").focus();
            }
        }

        return false;
    }
    else
    {       
        txt_Param=document.getElementById(Gridctrlstr+"txt_item_webfnparam");
        txt_Supplierid=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_id");
        txtNO = document.getElementById(Gridctrlstr + "txt_NO_txtsearch");
        cbo_Against=document.getElementById(pageCtrlBaseStr+"cboAgainst"); 
        txt_Param.value=",'" + txtNO.value +"',"+ txt_Supplierid.value +","+ hid_pr.value +","+ cbo_Against.value;
        return true;
    }
}