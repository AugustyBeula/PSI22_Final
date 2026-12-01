
// JScript File
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
  var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
  var txtPartnumber;
  var txtItem;
  var txtItem_id;
  var ddPOItem;
  var txtItemId;
  var txtRate;
  var txtQty;
  var dduom;
  var dduom_id;
  var txt_uomid;
  var txtAmount;
  var txtPOID;
  var txtPONO;
  var lblMsg;
  var txt_ChangeIndex;
  var txtQty;
  var txt_BaseUomScale;
  var txtPartnumberid;
  var txt_CR;
  var txtTaxID;
  var hidTaxpre;
  var txtPurReceiptDetailId;
 var txtPODetailId;
 var txttaxpercent;
 var txtPONOid;
 var ddPOItemid;
 var DDL_IsVat;
 var DDL_IsVat_id;
 var txt_Tax_id;
 var DDL_HSN;
 var DDL_HSN_id;
 var txt_CommodityID_id;
 var txt_EnterableQty;
 var txt_CurrentQty;
 var txt_DelFlg;
 
 var txt_Baseuom;
 var txt_Baseuomid;
 var txt_BaseQty;
 var txt_BaseRate; 
 var txt_UomScale;
 var hidUomConversion;
 var hidreateoverride;

 var txt_Packing;
 var txt_SerialNoType;
 var txt_SerialNoName;
 var hid_RowEdit;
 var hid_RowStatus;
 var HidSerialType;
 var HidSerialFlag;
 var HidPOQty;
 var HidPOPack;
 var HidPOScale;
 var pnlSerialNo;
 var grdSerialNo;
 var HidAllowedPOQty;
 var HidPackCount;
 var HidItemID;
 var HidPODetailID;
 
 // -- New Part Number Related Ctrl -- //        
    var pnlPartNumber;
    var lblItems;
    var lblItemStock;
    var hidNewItemID;
    var hidNewPartNumber;
    var hidOLDItemID;
    var hidOLDPartNumber;
    var hidStockFlag;
    var btnOk;
    var btnCancel;
 // -- New Part Number Related Ctrl -- //    
 
   var HidPartNumber;
   var txt_Service;
   
   var txtDiscountPercent;
   var txtDiscountAmount;
   var txt_ClassificationID;
   var txt_ItemRate;
     
   function fnGetGridElements() {
       txtPONO = document.getElementById(Gridctrlstr + "txt_PONo_txtsearch");
       txtPONOid = document.getElementById(Gridctrlstr + "txt_PONo_id");
       txtPOID = document.getElementById(Gridctrlstr + "txt_POID");
       ddPOItem = document.getElementById(Gridctrlstr + "dd_POItem_PODetailId_txtsearch");
       ddPOItemid = document.getElementById(Gridctrlstr + "dd_POItem_PODetailId_id");
       txtPODetailId = document.getElementById(Gridctrlstr + "txt_PODetailId");
       txtPartnumber = document.getElementById(Gridctrlstr + "txt_PartNumber_txtsearch");
       txtPartnumberid = document.getElementById(Gridctrlstr + "txt_PartNumber_id");
       txtItem = document.getElementById(Gridctrlstr + "txt_Item_txtsearch");
       txtItem_id = document.getElementById(Gridctrlstr + "txt_Item_id");
       txtItemId = document.getElementById(Gridctrlstr + "txt_Itemid");
       txtRate = document.getElementById(Gridctrlstr + "txt_Rate");
       txtQty = document.getElementById(Gridctrlstr + "txt_Qty");
       dduom = document.getElementById(Gridctrlstr + "DDL_uom_txtsearch");
       dduom_id = document.getElementById(Gridctrlstr + "DDL_uom_id");
       txtuomid = document.getElementById(Gridctrlstr + "txt_uomid");
       txt_UomScale = document.getElementById(Gridctrlstr + "txt_UomScale");
       txtAmount = document.getElementById(Gridctrlstr + "txt_Amount");
       txtQty = document.getElementById(Gridctrlstr + "txt_Qty");

       txtTaxID = document.getElementById(Gridctrlstr + "txt_TaxID");
       //  hidTaxpre=document.getElementById(Gridctrlstr+"txt_TaxPre");
       txtPurReceiptDetailId = document.getElementById(Gridctrlstr + "txt_PurReceiptDetailId");
       txttaxpercent = document.getElementById(Gridctrlstr + "txt_taxpercent");
       txt_ChangeIndex = document.getElementById(ctrlSecondstr + "txtChangeIndex");

       DDL_IsVat = document.getElementById(Gridctrlstr + "DDL_IsVat_txtsearch");
       DDL_IsVat_id = document.getElementById(Gridctrlstr + "DDL_IsVat_id");
       txt_Tax_id = document.getElementById(Gridctrlstr + "txt_TaxID");

       DDL_HSN = document.getElementById(Gridctrlstr + "DDL_HSN_txtsearch");
       DDL_HSN_id = document.getElementById(Gridctrlstr + "DDL_HSN_id");
       txt_CommodityID_id = document.getElementById(Gridctrlstr + "txt_CommodityID");

       txt_Baseuom = document.getElementById(Gridctrlstr + "txt_Baseuom");
       txt_Baseuomid = document.getElementById(Gridctrlstr + "txt_Baseuomid");
       txt_BaseQty = document.getElementById(Gridctrlstr + "txt_BaseQty");
       txt_BaseRate = document.getElementById(Gridctrlstr + "txt_BaseRate");
       txt_BaseUomScale = document.getElementById(Gridctrlstr + "txt_BaseUomScale");
       hidUomConversion = document.getElementById(pageCtrlStr + "hidUomConversion");
       txt_EnterableQty = document.getElementById(Gridctrlstr + "txt_EnterableQty");
       txt_CurrentQty = document.getElementById(Gridctrlstr + "txt_CurrentQty");
       txt_DelFlg = document.getElementById(Gridctrlstr + "txt_DelFlg");
       txt_CR = document.getElementById(Gridctrlstr + "txt_CR");
       hidreateoverride = document.getElementById(pageCtrlStr + "hidreateoverride");

       txt_Packing = document.getElementById(Gridctrlstr + "txt_Packing");
       txt_SerialNoType = document.getElementById(Gridctrlstr + "txt_SerialNoType");
       txt_SerialNoName = document.getElementById(Gridctrlstr + "txt_SerialNoName");
       txt_Service = document.getElementById(Gridctrlstr + "txt_Service");
       txt_ClassificationID = document.getElementById(Gridctrlstr + "txt_ClassificationID");

       hid_RowEdit = document.getElementById(ctrlBasestr + "hid_RowEdit");
       hid_RowStatus = document.getElementById(ctrlBasestr + "hid_RowStatus");
       HidSerialType = document.getElementById(ctrlBasestr + "HidSerialType");
       HidSerialFlag = document.getElementById(ctrlBasestr + "HidSerialFlag");

       HidPOQty = document.getElementById(ctrlBasestr + "HidPOQty");
       HidPOPack = document.getElementById(ctrlBasestr + "HidPOPack");
       HidPOScale = document.getElementById(ctrlBasestr + "HidPOScale");
       pnlSerialNo = document.getElementById(ctrlBasestr + "pnlSerialNo");
       grdSerialNo = document.getElementById(ctrlBasestr + "grdSerialNo");
       HidAllowedPOQty = document.getElementById(ctrlBasestr + "HidAllowedPOQty");
       HidPackCount = document.getElementById(ctrlBasestr + "HidPackCount");
       HidItemID = document.getElementById(ctrlBasestr + "HidItemID");
       HidPODetailID = document.getElementById(ctrlBasestr + "HidPODetailID");
       // -- New Part Number Related Ctrl -- //   
       pnlPartNumber = document.getElementById(pageCtrlStr + "pnlPartNumber");
       lblItems = document.getElementById(pageCtrlStr + "lblItems");
       lblItemStock = document.getElementById(pageCtrlStr + "lblItemStock");
       hidNewItemID = document.getElementById(pageCtrlStr + "hidNewItemID");
       hidNewPartNumber = document.getElementById(pageCtrlStr + "hidNewPartNumber");
       hidOLDItemID = document.getElementById(pageCtrlStr + "hidOLDItemID");
       hidOLDPartNumber = document.getElementById(pageCtrlStr + "hidOLDPartNumber");
       hidStockFlag = document.getElementById(pageCtrlStr + "hidStockFlag");
       btnCancel = document.getElementById(pageCtrlStr + "btnCancel");
       btnOk = document.getElementById(pageCtrlStr + "btnOk");
       // -- New Part Number Related Ctrl -- //  

       HidPartNumber = document.getElementById(ctrlBasestr + "HidPartNumber");

       txtDiscountPercent = document.getElementById(Gridctrlstr + "txt_Dic");
       txtDiscountAmount = document.getElementById(Gridctrlstr + "txt_DicAmount");
       txt_ItemRate = document.getElementById(Gridctrlstr + "txt_itemRate");
   }
          
         
          
       function fnGridValidate()
               {
              //
                     var strerrmsg="";
                     fnElements();
                     fnGetGridElements();
                     fnGridBtnCtrl(false, ctrlstrgrid);
                    
                    
                   if (cbo_Against.value == "2")
                    {
                     if(trimAll(txtPONOid.value)=="") 
                        strerrmsg+="PO NO\n"; 
                    }
                  
                    if(trimAll(txtPartnumber.value)=="") 
                       strerrmsg+="Part Number\n";
                        
                    if(trimAll(txtPartnumber.value)!="")    
                     if(trimAll(txtPartnumberid.value)=="")
                         strerrmsg+="Part Number\n";    
                        
//                    if(trimAll(txtPartnumber.value)=="")
//                     if(ddPOItem.value=="-1") 
//                        strerrmsg+="Item\n";
                    if(trimAll(txtPONO.value)!="")    
                    {
                     if(trimAll(ddPOItem.value)=="")
                       strerrmsg+="Part Number\n";

                    if(trimAll(ddPOItem.value)!="")
                      if(trimAll(document.getElementById(Gridctrlstr+"dd_POItem_PODetailId_id").value)=="")
                        strerrmsg+="Part Number\n";
                    }    
                    
                     if(txt_Packing.value=="")
                    txt_Packing.value="0";
                                                             
                    if(trimAll(txtItem_id.value)=="") 
                        strerrmsg+="Item \n";
                                              
                    if(trimAll(txt_ItemRate.value)=="" || parseFloat(txt_ItemRate.value)==0) 
                      strerrmsg+="item Rate\n";  
                      
                    if(trimAll(txtQty.value)=="" || parseFloat(txtQty.value)==0) 
                      strerrmsg+="Qty\n";
                        
                    if(dduom_id.value=="") 
                      strerrmsg+="UOM\n";
                    
                    if(trimAll(txtAmount.value)=="") 
                      strerrmsg+="Amount\n";
                      
                       if(trimAll(DDL_HSN_id.value)=="")
                            { 
                            strerrmsg+="HSN/SAC\n";
                            }   
                       
                    if(trimAll(hidUomConversion.value)=="1")
                     {
                     if(txt_Baseuom.value=="") 
                      strerrmsg+="UOM\n";
                      
                     if(trimAll(txt_BaseRate.value)==""|| parseFloat(txt_BaseRate.value)==0)  
                       strerrmsg+="Base Rate\n"; 
                       
                     if(trimAll(txt_BaseQty.value)==""|| parseFloat(txt_BaseQty.value)==0)  
                       strerrmsg+="Base Qty\n";  
                     }
                     
                     if(trimAll(txtDiscountPercent.value)=="")
                        txtDiscountPercent.value="0";
                        
                        if(trimAll(txtDiscountAmount.value)=="")
                        txtDiscountAmount.value="0";
                        
                     if(txtDiscountPercent.value==""||parseFloat(txtDiscountPercent.value)==0)
                     {
                     txtDiscountPercent.value=0;
                     txtDiscountAmount.value=0;
                        if(txtuomid.value != txt_Baseuomid.value)
                             {   
                                    if(txt_BaseRate.value>0)
                                    {
                                      if(txt_BaseQty.value !=0&&txt_BaseRate.value>0)
                                       {    
                                        txt_BaseRate.value=(txt_ItemRate.value*txtQty.value)/txt_BaseQty.value;
                                        txt_BaseRate.value=custRound(txt_BaseRate.value,RatePrecision);   
                                        fnreplacezero(txt_BaseRate);
                                        }
                             
                                       else
                                        {
                                       txt_BaseRate.value=(txt_ItemRate.value*txtQty.value)/txt_BaseQty.value;
                                       txtRate.value=(txt_ItemRate.value*txtQty.value)/txtQty.value;
                                       txtRate.value=custRound(txtRate.value,RatePrecision);
                                       }
                                     }
                               }
                         else
                            {
                              txtRate.value=(txt_ItemRate.value*txtQty.value)/txtQty.value;
                              txtRate.value=custRound(txtRate.value,RatePrecision);
                              txt_BaseRate.value=custRound(txtRate.value,RatePrecision);
                              fnreplacezero(txt_BaseRate);
                             }
                      txtAmount.value=txtRate.value*txtQty.value;
                      txtAmount.value=custRound(txtAmount.value,RatePrecision);
                      }
                      else
                      {
                         if((parseFloat(txt_ItemRate.value)>0)&&(parseFloat(txtDiscountPercent.value)>0)==true)
                            {
                            if(txtDiscountPercent.value <= parseFloat(99.99))
                            {
                             txtDiscountAmount.value=(parseFloat(txt_ItemRate.value)*parseFloat(txtQty.value))*(parseFloat(txtDiscountPercent.value)/parseFloat(100));
                             txtAmount.value=(parseFloat(txtRate.value)*parseFloat (txtQty.value));
                             txtDiscountAmount.value=custRound(txtDiscountAmount.value,RatePrecision)
                             if (txt_Baseuomid.value==txtuomid.value)
                             {
                             txtRate.value= txtAmount.value/parseFloat(txtQty.value);
                             txtRate.value=custRound(txtRate.value,RatePrecision);
                             txt_BaseRate.value= txtAmount.value/parseFloat(txt_BaseQty.value);
                             txt_BaseRate.value=custRound(txt_BaseRate.value,RatePrecision);
                             }
                             else
                             {
                             txtRate.value= txtAmount.value/parseFloat(txtQty.value);
                             txtRate.value=custRound(txtRate.value,RatePrecision);
                             txt_BaseRate.value=custRound(txt_BaseRate.value,RatePrecision);   
                             fnreplacezero(txt_BaseRate);
                             }
                             }
                             else
                             {
                             strerrmsg+="Discount Percentage Should be Less than 99.99"
                             }
                    }
                    }
//                   if((txt_Packing.value=="" || txt_Packing.value=="0") && (txt_SerialNoType.value!="0"))
//                      strerrmsg+="pkg\n";
                 
                  if(txt_SerialNoType.value!="0")
    {
        if(trimAll(HidSerialFlag.value)!="1")
            strerrmsg+="Serial Number details\n";
    }
    
    if ((grdSerialNo!= null) && (txt_SerialNoType.value!="0"))
    {
        
        for(inti=0;inti<=grdSerialNo.rows.length-2;inti++)
        {
            if((inti + 2) < 10)
                strPrefix = "grdSerialNo_ctl0";
            else
                strPrefix="grdSerialNo_ctl";
                
            txtSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtSerialNo"); 
            txt_SnoQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtQuantity");

            if(trimAll(txtSerialNo.value)=="")
                    strerrmsg+= "SerialNo should not be Empty \n";
                    
            if(trimAll(txt_SnoQty.value)=="")
                    strerrmsg+= "Quantity should not be Empty \n";
                    
            if (strerrmsg != "")
            {
                alert("Enter Valid Data for \n"+ strerrmsg);
                fnGridBtnCtrl(true, ctrlstrgrid);
                return false;
            }
        }
    
    }
    
//umai 28-Nov-2014 avoid pkg changes during insert mode
//    if(trimAll(hid_RowEdit.value)!="0")
//    { 
        if(trimAll(txt_SerialNoType.value)!="0")
        {
            if (parseFloat(txtQty.value) != parseFloat(HidAllowedPOQty.value))
               strerrmsg+="Qty must be match with SerialNo Qty\n";
        
//            if(trimAll(txt_SerialNoType.value)=="2")
//            { 
                if(parseFloat(trimAll(txt_Packing.value))!=parseFloat(trimAll(HidPOPack.value)))
                    strerrmsg+="Pkg must be match with SerialNo Pkg\n"; 
//            }
        }
//    }
    
                    if(trimAll(DDL_IsVat_id.value)=="") 
                       strerrmsg+="Tax\n";
                       
                    fnreplacezero(txtQty);
                    var lblMsg=document.getElementById("lblmsg");
                    lblMsg.innerText="";

                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            fnGridBtnCtrl(true, ctrlstrgrid);
                            return false;
                        }
                    else
                        fnTruncateDecimal(txtAmount);
                        fnTruncateDecimal(txtRate);
                        fnTruncateDecimal(txtQty);
                        txtQty.value=custRound(txtQty.value,txt_UomScale.value);
                        txtRate.value=custRound(txtRate.value,RatePrecision);
                        txtAmount.value=custRound(txtAmount.value,RatePrecision);
                        hid_RowEdit.value = "0"; 
                        HidAllowedPOQty.value ="";
                        HidSerialFlag.value="0";                        
                        return true;
            }
        
        
     function fnChange(flag)
        { 
      //    
           var strerrmsg="";
           fnElements(); 
           fnGetGridElements();
           
            if(trimAll(txt_ItemRate.value)=="") 
                txt_ItemRate.value="0.00"
          
                    
          if(flag=="1")
            {                         
              if(trimAll(txt_ItemRate.value)=="") 
                  txt_ItemRate.value="";
                   
              else if(parseFloat(txt_ItemRate.value)!=0)
                  txt_ItemRate.value=custRound(txt_ItemRate.value,RatePrecision);
                   txtRate.value=custRound(txt_ItemRate.value,RatePrecision);
                   
                  txt_CR.value="3";
                  
              if(trimAll(txt_ItemRate.value)==0)
               { 
                 strerrmsg+="item Rate must be greater then zero\n"; 
                 txtDiscountAmount.value=0;
                 txtRate.value=0;
                 txtAmount.value=0;
               }
               //txt_BaseQty.value=custRound(txtQty.value,txt_BaseUomScale.value);
//              else
//               {
//                  if(txtuomid.value != txt_Baseuomid.value)
//                   {
//                     txt_BaseQty.disabled=false;
//                     txt_BaseRate.value="";
//                     
//                   }
//                  else
//                   {
//                     txt_BaseQty.value=custRound(txtQty.value,txt_BaseUomScale.value);
//                     txt_BaseRate.value=custRound(txtRate.value,RatePrecision);
//                     fnreplacezero(txt_BaseRate);
//                     fnreplacezero(txt_BaseQty);
//                   }
//               }   
            }
          else
            {   
              if(trimAll(txtQty.value)=="")
              { 
                 strerrmsg+="Qty\n";
                 return false;
                 }
                   
            }
          
           if(flag=="2")
             {
               if(txtuomid.value != txt_Baseuomid.value)
                    {
                    txt_BaseQty.disabled=false;
                    txt_BaseQty.value=0;
                     }
                  else
                    {
                    txt_BaseQty.disabled=true;
                    txt_BaseQty.value=custRound(txtQty.value,txt_BaseUomScale.value);
                    if (txtDiscountAmount.value>0)
                      {
                       txt_BaseRate.value=txtAmount.value/txt_BaseQty.value;
                       }
                   
                      fnreplacezero(txt_BaseQty);
                     }
               } 
               if(flag==4)
             {
          //  ]
                 if(trimAll(txtQty.value)=="")
                      { 
                          strerrmsg+="Qty\n";
                          }
                  if (txt_ItemRate.value=="")
                        {
                  strerrmsg +="Item Rate\n"
                        }
                   if (txtDiscountPercent.value =="" || txtDiscountPercent.value==0||txt_ItemRate.value==0)
                      {
                        txtDiscountAmount.value=0
                      }
                    else
                     {
                if (txtDiscountPercent .value > 99.99)
                  {
                  strerrmsg="Discount% Should be less than 99.99%"
                  return false;
                  }
              if (strerrmsg == "")
                 {
                 if ((txt_ItemRate.value>0) && (txtQty.value >0)==true)
                       {
                        txtDiscountAmount.value=(parseFloat(txt_ItemRate.value)*parseFloat(txtQty.value))*(parseFloat(txtDiscountPercent.value)/parseFloat(100));
                        txtDiscountAmount.value=custRound(txtDiscountAmount.value,RatePrecision);
                       txtAmount.value = (parseFloat(txt_ItemRate.value)*parseFloat (txtQty.value))- txtDiscountAmount.value;
                        if (txt_BaseQty.value > 0)
                        {
                        txt_BaseRate.value=(parseFloat(txtRate.value)*parseFloat(txtQty.value))/txt_BaseQty.value;
                        txtRate.value=(parseFloat(txtRate.value)*parseFloat(txtQty.value))/txtQty.value;
                        txtRate.value=custRound(txtRate.value,RatePrecision);
                        }
                        }
                 else
                        {
                        txtDiscountAmount.value="";
                        txtAmount.value=parseFloat(txtRate.value)*parseFloat(txtQty.value);
                        }
                if(txtDiscountPercent.value ==0)
                        {
                        txtDiscountAmount.value="";
                        txtAmount.value=parseFloat(txtRate.value)*parseFloat(txtQty.value);
                        }
                else
                        {
                        txtDiscountAmount.value=(parseFloat(txt_ItemRate.value)* parseFloat(txtQty.value))*(parseFloat(txtDiscountPercent.value)/parseFloat(100));
                       txtDiscountAmount.value=custRound(txtDiscountAmount.value,RatePrecision);
                       txtAmount.value = (parseFloat(txt_ItemRate.value)*parseFloat (txtQty.value))- txtDiscountAmount.value;
                        }
                }
             else
             {
             alert(strerrmsg);
             }
             }
         }     
            
             if(trimAll(txtQty.value)=="") 
                txtQty.value="0.00"    
              if(fnIsValidNumber(txtQty.value)==false)
                {
                  txtQty.value="";
                  txtAmount.value="";
                  return false;
                }   
                
              if((parseFloat(txt_ItemRate.value)>0))
                    {
                    txtDiscountAmount.value=(parseFloat(txt_ItemRate.value)*parseFloat(txtQty.value))*(parseFloat(txtDiscountPercent.value)/parseFloat(100));
                    txtDiscountAmount.value=custRound(txtDiscountAmount.value,RatePrecision);
                    txtAmount.value = (parseFloat(txt_ItemRate.value)*parseFloat (txtQty.value))- txtDiscountAmount.value;
                   // txt_BaseRate.value=txtAmount.value/txt_BaseQty.value;
                    }
                    else
                    {
                    txtAmount.value=parseFloat(txt_ItemRate.value)*parseFloat(txtQty.value);
                    }
                txtRate.value=txtAmount.value/parseFloat(txtQty.value);
                txtRate.value=custRound(txtRate.value,RatePrecision);
                txtAmount.value=custRound(txtAmount.value,RatePrecision);
               
               if(txtuomid.value != txt_Baseuomid.value)
                {   
                 if(txt_BaseQty.value !=0)
                    {    
                       txt_BaseRate.value=(parseFloat(txtRate.value)*parseFloat(txtQty.value))/txt_BaseQty.value;
                       txt_BaseRate.value=custRound(txt_BaseRate.value,RatePrecision);   
                       fnreplacezero(txt_BaseRate);
                     }
                  else
                   {
                      txt_BaseRate.value="0";
                    }  
                }
               else
                {
                   if (txtDiscountAmount.value>0)
                    {
                    txt_BaseRate.value=(parseFloat(txt_ItemRate.value)*parseFloat(txtQty.value))/txt_BaseQty.value;
                    txtRate.value=txtAmount.value/txtQty.value;
                    txtRate.value=custRound(txtRate.value,RatePrecision);
                     }
                   else
                    {
                   txtRate.value=txtAmount.value/txtQty.value;
                   txtRate.value=custRound(txtRate.value,RatePrecision);
                   txt_BaseRate.value=custRound(txtRate.value,RatePrecision);
                   fnreplacezero(txt_BaseRate);
                    }
            
              
             if(flag=="3")
              {
//               txt_BaseRate.value=txtAmount.value/txt_BaseQty.value;
//               txt_BaseRate.value=custRound(txt_BaseRate.value,RatePrecision);
//               fnreplacezero(txt_BaseRate);
              }   
                    
                fnreplacezero(txtAmount);
                fnreplacezero(txtRate);
                fnreplacezero(txtQty);     
                fnreplacezero(txt_BaseQty); 
                txtQty.value=custRound(txtQty.value,txt_UomScale.value);
                txt_BaseQty.value=custRound(txt_BaseQty.value,txt_BaseUomScale.value);    
                    
                    if(strerrmsg!="")
                        {
                            txtRate.value=custRound(txtRate.value,RatePrecision);
                            txtAmount.value=custRound(txtAmount.value,RatePrecision);
                            txtQty.value=custRound(txtQty.value,txt_UomScale.value);
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                        //  txt_CR.value="3";
                        ctrlColor();
                        if(fnIsValidNumber(txtAmount.value)==false)
                        txtAmount.value="";
                        //return true;
                        //else
                    fnreplacezero(txtAmount);
                    fnreplacezero(txtRate);
                    fnreplacezero(txtQty); 
                    return true;
                    }
        }
//                    if (strerrmsg !="")
//                    {
//                    alert(strerrmsg)
//                    }
            

        
                 
    function fnSelectItem(selIndex)
  
                   {
                        
                      fnElements();
                       fnGetGridElements();
                       hid_sid.value=document.getElementById(pageCtrlStr+"usrctrlSupplier_id").value;
                       txt_ChangeIndex.value=selIndex;
                       
                        if(selIndex==1)
                        {
                         if(trimAll(txtPONO.value)=="")
                            {  
                                alert("Enter PO Number");
                                return false;
                            }
                            else
                            {    
                                return true;
                            }
                           
                         }
                         
                         if(selIndex==2)
                         {
                           if(trimAll(txtPONO.value)=="")
                            {  
                                alert("Enter PO Number");
                                return false;
                            }
                            if(ddPOItem.value=="-1")
                            {  
                                alert("Select an Item");
                                txtItem.value="";
                                txtRate.value="";
                                txtQty.value="";
                                dduom.value="";
                                dduom_id.value="";
                                txtAmount.value="";
                                return false;
                            }
                            else
                            {
//Nathan 17-Apr-2009                            
//                                var PONOID = txtPONO.value;
//                                var PONOIDCode=PONOID.split("/")
//                                txtPONO.value=PONOIDCode[0];
//Nathan 17-Apr-2009                            
                            }
                         }
                       if(selIndex==3)
                         {
                         if(trimAll(txtPartnumber.value)=="")
                            {  
                                alert("Enter Part Number");
                                return false;
                            }
                           else
                           {
                           
                            // -- New Part Number Related Ctrl -- //            
                            var Itemcode = new Array();
                            var strtxt=txtPartnumber.value;
                            Itemcode = strtxt.split(",");
                            if (Itemcode.length > 1) {
                                txtPartnumber.value = Itemcode[0];
                                txtItem_id.value = txtPartnumberid.value;
                                if (Itemcode[2] == txtPartnumberid.value) {
                                    var strParam = "";
                                    strParam = fnconcat("itemcode", OleDbTypeVarChar, Itemcode[0], 1);
                                    strParam += fnconcat("BranchID", OleDbTypeInteger, hid_branchid.value, 1);
                                    strParam += fnconcat("Date", OleDbTypeDBDate, txt_Date.value, 0);
                                    fnCallWS("TN_PurchaseReceipt_Service", strParam, "fn_GetItemData", "fn_RetItemDet")
                                }
                                else {
                                    pnlPartNumber.style.display = "table-cell";
                                    lblItems.innerText = "Selected Part No '" + Itemcode[0] + "' is now available as New Part No '" + Itemcode[3] + "' \nIf you want to switch to New Part No'" + Itemcode[3] + "' \nPress OK"

                                    hidNewItemID.value = Itemcode[2];
                                    hidNewPartNumber.value = Itemcode[3];
                                    hidOLDItemID.value = txtPartnumberid.value;
                                    hidOLDPartNumber.value = Itemcode[0];
                                    if (hidStockFlag.value == "1") {
                                        btnCancel.style.display = "none";
                                        btnOk.style.display = "none";
                                        var strParam = "";
                                        strParam = txtPartnumberid.value + ',' + Itemcode[2];
                                        SearchList.fn_GetItemStock(strParam, fnReturnItemStock);
                                    }
                                }
                            }
                            // -- New Part Number Related Ctrl -- //                        
                       }
                    }
  
                      
                     if(selIndex==2)
                         {
                         //
                        fnGetGridElements();
                        
                         var Itemcode = new Array();
                        var strtxt=document.getElementById(Gridctrlstr+"dd_POItem_PODetailId_txtsearch").value;
                        Itemcode = strtxt.split(",");
                        if (Itemcode.length > 1) {
                            ddPOItem.value = Itemcode[0];
                            txtItem_id.value = ddPOItemid.value;
                            //                        var strtxt=ddPOItem.value;
                            //                        Itemcode = strtxt.split(":");
                            //                        var strParam="";
                            //                        txtPODetailId.value=Itemcode[1];
                            //                        txtPartnumber.value=Itemcode[0];
                            //                        txtPartnumberid.value=Itemcode[1];
                            //  strParam =fnconcat("PurchaseOrderDetailID" , OleDbTypeInteger  ,txtPurReceiptDetailId.value,1);

                            strParam = fnconcat("PurchaseOrderDetailID", OleDbTypeInteger, ddPOItemid.value, 1);
                            strParam += fnconcat("PurchaseReceiptID", OleDbTypeInteger, hid_id.value, 0);
                            fnCallWS("TN_PurchaseReceipt_Service", strParam, "fn_GetPurchasepartnoDet", "fn_RetPurchasepartnoDet")
                        }
                        }
                        
                        
                          if(selIndex==1)
                        {
                        
//                        var Itemcode = new Array();
//                        var strtxt=txtPartnumber.value;
//                        Itemcode = strtxt.split(",");
//                        txtPartnumber.value = Itemcode[0];    
//                        txt_Supplierid=document.getElementById(pageCtrlStr+"usrctrlSupplier_id");

//                        var strParam="";
//                        strParam =fnconcat("NO" , OleDbTypeInteger  ,txtPONO.value,1);
//                        strParam +=fnconcat("Branchid" , OleDbTypeInteger, hid_branchid.value,1);
//                        strParam +=fnconcat("Year" , OleDbTypeInteger ,hid_year.value,1);
//                        strParam +=fnconcat("SupplierID" , OleDbTypeInteger  ,txt_Supplierid.value,1);
//                        strParam +=fnconcat("PurchaseReceiptID" , OleDbTypeInteger  ,hid_id.value,0);
//                        fnCallWS("TN_PurchaseReceipt_Service",strParam,"fn_GetPurchasenoDet","fn_RetPurchasenoDet")
//                        
                        }
                        
                      if(selIndex==4) 
                        {
                           if(trimAll(DDL_IsVat_id.value)=="")
                            {  
                                alert("Enter Tax Percent");
                                return false;
                            }
                            else
                            {
                            document.getElementById(Gridctrlstr+"DDL_IsVat_txtsearch").value=DDL_IsVat.value;
                            document.getElementById(Gridctrlstr+"DDL_IsVat_id").value=DDL_IsVat_id.value;
                            document.getElementById(Gridctrlstr+"txt_TaxID").value=DDL_IsVat_id.value;
                            }
                        }
                        
                           if(selIndex==6) 
                        {
                           if(trimAll(DDL_HSN_id.value)=="")
                            {  
                                alert("Enter HSN/SAC");
                                return false;
                            }
                            else
                            {
                            document.getElementById(Gridctrlstr+"DDL_HSN_txtsearch").value=DDL_HSN.value;
                            document.getElementById(Gridctrlstr+"DDL_HSN_id").value=DDL_HSN_id.value;
                            document.getElementById(Gridctrlstr+"txt_CommodityID").value=DDL_HSN_id.value;
                            }
                        }
                        
                        if(selIndex==5) 
                        {
                           if(trimAll(dduom_id.value)=="")
                            {  
                                alert("Enter UOM");
                                return false;
                            }
                            else 
                            {
                             var Itemid = new Array();
                             var strtxt=dduom_id.value;
                             Itemid = strtxt.split(",");
                             
                            document.getElementById(Gridctrlstr+"DDL_uom_txtsearch").value=dduom.value;
                            document.getElementById(Gridctrlstr+"DDL_uom_id").value=Itemid[0];
                            document.getElementById(Gridctrlstr+"txt_uomid").value=Itemid[0];
                            document.getElementById(Gridctrlstr+"txt_UomScale").value=Itemid[1];
                            }
                            if(txtuomid.value != txt_Baseuomid.value)
                            {
                            txt_BaseQty.disabled=false;
//                            txt_BaseRate.disabled=false;
                            txt_BaseQty.value="0";
                            txt_BaseRate.value="0";
                            }
                            else
                            {
                            txt_BaseQty.value=custRound(txtQty.value,txt_BaseUomScale.value);
                            txt_BaseRate.value=custRound(txtRate.value,RatePrecision);
                            txt_BaseQty.disabled=true;
//                            txt_BaseRate.disabled=true;
                            }
                        } 
                       
                        if(selIndex==7)
                        {
                                fnGetGridElements();
                                fnElements();
                                if (cbo_Against.value == "1") {
                                    if (trimAll(txtItem.value) == "") {
                                        alert("Enter Item Name");
                                        return false;
                                    }
                                    else {
                                        var Itemcode = new Array();
                                        var strtxt = txtItem.value;
                                        Itemcode = strtxt.split(",");
                                        if (Itemcode.length > 1) {
                                            txtPartnumber.value = Itemcode[1];
                                            txtItem.value = Itemcode[0];
                                            txtPartnumberid.value = txtItem_id.value;

                                            var strParam = "";
                                            strParam = fnconcat("itemcode", OleDbTypeVarChar, Itemcode[1], 1);
                                            strParam += fnconcat("BranchID", OleDbTypeInteger, hid_branchid.value, 1);
                                            strParam += fnconcat("Date", OleDbTypeDBDate, txt_Date.value, 0);
                                            fnCallWS("TN_PurchaseReceipt_Service", strParam, "fn_GetItemData", "fn_RetItemDet")
                                        }
                                    }
                                }
                                else {
                                    var Itemcode = new Array();
                                    var strtxt = document.getElementById(Gridctrlstr + "txt_Item_txtsearch").value;
                                    Itemcode = strtxt.split(",");
                                    if (Itemcode.length > 1) {
                                        ddPOItem.value = Itemcode[1];
                                        txtItem.value = Itemcode[0];
                                        ddPOItemid.value = txtItem_id.value;

                                        strParam = fnconcat("PurchaseOrderDetailID", OleDbTypeInteger, txtItem_id.value, 1);
                                        strParam += fnconcat("PurchaseReceiptID", OleDbTypeInteger, hid_id.value, 0);
                                        fnCallWS("TN_PurchaseReceipt_Service", strParam, "fn_GetPurchasepartnoDet", "fn_RetPurchasepartnoDet")
                                    }
                                }
                        }
                        
                  }      
                  
                  
         function fn_RetPurchasenoDet(result)
                {
                fnGetGridElements();
                 
               //alert(result);
               var strallitems = result.split("^");
            
             //  var strItemCodeNm= result.split("~");
               var strItemCodeNm=strallitems[2].split("~");
               
               for(i=0;i<strItemCodeNm.length-1;i++)
               {
               var StrItems = strItemCodeNm[i].split("$");
               var OptNew = document.createElement('option');
                OptNew.text = StrItems[0];
                OptNew.value = StrItems[1];
                ddPOItem.add(OptNew);  
                txtPartnumberid.value = StrItems[1];
               }
                txtPartnumber.value = StrItems[3];
                txtPurReceiptDetailId.value=strallitems[1];
               if(ddPOItem.length==2)
               {
                  ddPOItem.selectedIndex=1;
                  fnSelectItem(2);
               }
//                var stritemdet = result;
//                var stritems = stritemdet.split("^");
//                var elOptNew = document.createElement('option');
//                elOptNew.text = stritems[3];
//                elOptNew.value = stritems[4];
//                ddPOItem.add(elOptNew);  
//            //    txtPONO.value = stritems[3];
//              //  txtPOID.value = stritems[1];
                 txtPODetailId.value = strallitems[4];
                 txtPartnumber.value = StrItems[3];
                 txtPurReceiptDetailId.value=strallitems[1];
//                //ddPOItem.value=stritems[3];
                
                  }
                  
                  
            function fn_RetPurchasepartnoDet(result)
                  {
                //
                   fnGetGridElements();
                   var stritemdet = result;
                   var stritems = stritemdet.split("^");
               
                  if (stritems.length !=0)
                    {

                        if(hidreateoverride.value=="0")
                            {       
                                txt_ItemRate.disabled=true;       
                                txt_ItemRate.className="txtbox_bold";
                            } 
                        else
                            {       
                                txt_ItemRate.disabled=false;        
                                txt_ItemRate.className="txtbox";
                                
                            }
                            hid_RowStatus.value="0";
                            txtPONOid.value = stritems[0];
                            txtPOID.value = stritems[0];
                            //ddPOItem
                            //ddPOItemid
                            ddPOItemid.value =  stritems[2]; 
                            txtPODetailId.value = stritems[2];
                            txtPartnumber.value = stritems[1];
                            txtPartnumberid.value = stritems[4];
                            txtItem.value = stritems[3];
                            txtItemId.value = stritems[4];
                            txtPurReceiptDetailId.value = stritems[5];
                            dduom.value = stritems[6];
                            dduom_id.value = stritems[7];
                            txtuomid.value = stritems[7];
                            txt_UomScale.value = stritems[8];
                            txtQty.value = stritems[9];
                            txtRate.value = stritems[10];
                            txtAmount.value = stritems[11];
                            txt_Baseuom.value = stritems[12];
                            txt_Baseuomid.value = stritems[13];
                            txt_BaseUomScale.value = stritems[14];
                            txt_ItemRate.value = stritems[32];
                            if(txtuomid.value != txt_Baseuomid.value)
                             {
                               txt_BaseQty.disabled=false;
                               txt_BaseQty.value=stritems[15];
//                               txt_BaseRate.value = stritems[16];
                             }
                             else
                             {
                               txt_BaseQty.disabled=true;
                               txt_BaseQty.value=stritems[9];
//                               txt_BaseRate.value = stritems[10];
                             } 
                            DDL_IsVat.value = stritems[17];
                            DDL_IsVat_id.value = stritems[18];
                            txt_Tax_id.value = stritems[18];
                            txt_EnterableQty= stritems[19];
                            txt_CurrentQty= stritems[20];
                            txt_DelFlg= stritems[21];
                            txt_CR= stritems[22];
                            txt_Packing.value=stritems[23];
                            txt_SerialNoType.value=stritems[24];
                            HidSerialType.value=stritems[24];
                            txt_SerialNoName.value=stritems[25];
                            txt_Service.value=stritems[26];
                            txt_CommodityID_id.value=stritems[27];
                            DDL_HSN_id.value=stritems[27];
                            DDL_HSN.value=stritems[28];
                            txtDiscountPercent.value = stritems[29];
                            txtDiscountAmount.value = stritems[30];
                            txt_ClassificationID.value = stritems[31];
                            
                            if(stritems[26]==1)
                            {
                            //txtQty.value=1;
                            //txtQty.disabled=true;
                            txt_BaseQty.value=txtQty.value;
                            txt_BaseQty.disabled=true;
                            }
                            else
                            {
                            txtQty.disabled=false;
                            if(txtuomid.value != txt_Baseuomid.value)
                             {
                            txt_BaseQty.disabled=false;
                            }
                            else
                            {
                            txt_BaseQty.disabled=true;
                            }
                            }
                            
                            if(stritems[31] !=1)
                            {
                            DDL_IsVat.disabled=true;
                            }
                            else
                            {
                            DDL_IsVat.disabled=false;
                            }
                            
                            fnreplacezero(txtRate);
                            fnreplacezero(txtAmount);
                            fnreplacezero(txtQty);
                            fnreplacezero(txt_BaseQty);
                            fnreplacezero(txt_BaseRate);
                            
                             var rt=txtRate.value
                             var qt=txtQty.value 
                             var baseQty=txt_BaseQty.value
                             //if(txtDiscountAmount.value > 0)
                            // {
                            // var amt = ((parseFloat(rt)*parseFloat(qt)) - txtDiscountAmount.value)
                            // }
                             //else
                            // {
                            // var amt = parseFloat(rt)*parseFloat(qt)
                             //}
                             var amt=txtAmount.value;
                             if(parseFloat(baseQty)>0)
                                var baseRate=((parseFloat(amt))/parseFloat(baseQty))
                             else
                                var baseRate="0"
    
                          
                            txtQty.value=custRound(txtQty.value,txt_UomScale.value);  
                            txtRate.value=custRound(txtRate.value,RatePrecision);
                            txtAmount.value=custRound(String(amt),2);
                            txt_BaseRate.value=custRound(String(baseRate),2);
                            txt_BaseQty.value=custRound(txt_BaseQty.value,txt_BaseUomScale.value);
                            txt_BaseRate.value=custRound(txt_BaseRate.value,RatePrecision);
                            
                            fnreplacezero(txt_BaseRate);
                            fnreplacezero(txt_BaseQty);
                            fnreplacezero(txtRate);
                            fnreplacezero(txtQty);
                            fnreplacezero(txtAmount);
                            ctrlColor();
                    }
                  }
                  
                  
//                  
         function ctrlColor()
            {
             //
                fnElements();
                fnGetGridElements();
                var rateover = document.getElementById(pageCtrlStr+"hidreateoverride"); 
               var qtyover =  document.getElementById(pageCtrlStr+"hidqtyoverridable"); 
            
//              if(cbo_Against.value=="2")
//              {
//               if(qtyover.value=="1")
//                        txtQty.disabled=false;
//                        
//                    else
//                        txtQty.disabled=true;
//                        txtQty.className="txtbox_bold";
//               }               
               
                if(txt_CR.value=="1" )
                {
                  //  txtRate.className=ItemRateCtrl;
                  txt_ItemRate.className=ItemRateCtrl;
                    if(rateover.value=="1")
                        //txtRate.disabled=false;
                        txt_ItemRate.disabled=false;
                    else
                       // txtRate.disabled=true;
                       txt_ItemRate.disabled=true;
                       
                }
                if(txt_CR.value=="3")
                {
                   // txtRate.className=ChangedRateCtrl;
                   txt_ItemRate.className=ChangedRateCtrl;
                    if(rateover.value=="1")
                        //txtRate.disabled=false;
                        txt_ItemRate.disabled=false;
                    else
                       // txtRate.disabled=true;
                       txt_ItemRate.disabled=true;
                       
                }
                if(txt_CR.value=="2")
                {
                   // txtRate.className=WithOutItemRateCtrl;
                   txt_ItemRate.className=WithOutItemRateCtrl;
                    if(rateover.value=="1")
                        //txtRate.disabled=false;
                        txt_ItemRate.disabled=false;
                    else
                        //txtRate.disabled=true;
                        txt_ItemRate.disabled=true;
                        
                }
            }
//            
                  
//                  
//                   function ctrlColor()
//            {
//                fnGetGridElements();
//                var rateover = document.getElementById(pageCtrlStr+"hidreateoverride"); 
//               txt_CR=document.getElementById(Gridctrlstr+"txt_CR");
//             
//                if(txt_CR.value=="1")
//                {
//                //    txtRate.className=CustomerRateCtrl;
//                }
//                if(txt_CR.value=="2" )
//                {
//                    txtRate.className=ItemRateCtrl;
//                }
//                if(txt_CR.value=="4")
//                {
//                txtRate.className=ChangedRateCtrl;
//                }
//                if(txt_CR.value=="3")
//                {
//                txtRate.className=WithOutItemRateCtrl;
//                }
//            }
            
            function fncolorgrid()
            {
                fnGetGridElements();
                gv_ID=document.getElementById(ctrlstr+"GV_IdeaGrid");
                
                if (gv_ID!= null)
                {
                    for(i=0;i<gv_ID.rows.length;i++)
                    {            
                        if (gv_ID.rows[i].cells[28].innerText == "1")
                            gv_ID.rows[i].cells[13].className=ItemRate;
                         

                        if (gv_ID.rows[i].cells[28].innerText == "2")
                           gv_ID.rows[i].cells[13].className=WithOutItemRate;
                           

                        if (gv_ID.rows[i].cells[28].innerText == "3")
                           gv_ID.rows[i].cells[13].className=ChangedRate;

                    }
                    ctrlColor();
                    txtRate.style.cssClass="grid_color";
                }
            }
                
                  
                  
         function fn_RetItemDet(result)
            {
            //
                 
                fnGetGridElements();
                var stritemdet = result;
                var stritems = stritemdet.split("^");
                var rateover = document.getElementById(pageCtrlStr+"hidreateoverride"); 
                var qtyover =  document.getElementById(pageCtrlStr+"hidqtyoverridable"); 
                 if (stritems.length !=0)
                    {
                        if(rateover.value=="0")
                        {       
                           // txtRate.disabled=true;
                           // txtRate.className="txtbox_bold";
                           txt_ItemRate.disabled=true;
                           txt_ItemRate.className="txtbox_bold";
                        } 
                        
//                          if(qtyover.value=="0")
//                        {       
//                            txtQty.disabled=true;
//                            txtQty.className="txtbox_bold";
//                        } 
                        
                        
//                          document.getElementById(Gridctrlstr+"DDL_IsVat_txtsearch").value=DDL_IsVat.value;
//                            document.getElementById(Gridctrlstr+"DDL_IsVat_id").value=DDL_IsVat_id.value;
//                            document.getElementById(Gridctrlstr+"txt_TaxID").value=DDL_IsVat_id.value;
//                            
                            fnTruncateDecimal(txtRate);
                            hid_RowEdit.value="0"
                            hid_RowStatus.value="0"
                            txtItem.value = stritems[0];
                            txtItemId.value = stritems[1];
                            txt_ItemRate.value=stritems[2];
                            txtRate.value = stritems[2];
                            txtTaxID.value = stritems[3];
                            DDL_IsVat_id.value= stritems[3];
                            DDL_IsVat.value=stritems[4];
                          //  hidTaxpre.value=stritems[4];                            
                            txt_BaseUomScale.value = stritems[7];                                                        
                            txtQty.value = stritems[8];
                            txt_BaseQty.value = stritems[8];
                            txt_CR.value =stritems[9];
                            txtPartnumberid.value=stritems[1];
                            ddPOItem.value=stritems[1]; //shan final
                    
                            dduom.value = stritems[12];
                            dduom_id.value = stritems[10];
                            txtuomid.value = stritems[10];
                            txt_UomScale.value = stritems[11];
                            
                            txt_Baseuom.value = stritems[5];
                            txt_Baseuomid.value = stritems[6];
                            //txt_TransQty.value
                            txt_BaseRate.value = stritems[2];
                            
                            txt_Packing.value=stritems[13];
                            txt_SerialNoType.value=stritems[14];
                            HidSerialType.value=stritems[14];
                            txt_SerialNoName.value=stritems[15];
                            txt_Service.value=stritems[16];
                            txt_CommodityID_id.value=stritems[17];
                            DDL_HSN_id.value =stritems[17];
                            DDL_HSN.value=stritems[18];
                            txt_ClassificationID.value=stritems[19];
//                             txtPOID.value = stritems[9];
//                             txtPONOid.value = stritems[9];  
                            //   alert(txt_CR.value);
                         //   txtAmount.value =stritems[10];
                        
                        if(stritems[19]==1)
                        {
                        DDL_IsVat.disabled=false;
                        }
                        else
                        {
                        DDL_IsVat.disabled=true;
                        }
                        
                        if(stritems[16]==1)
                        {
                        //txtQty.value=1;
                        //txtQty.disabled=true;
                        txt_BaseQty.value=txtQty.value;
                        txt_BaseQty.disabled=true;
                        if(txt_ItemRate.value > 0)
                        {
                        txtAmount.value = parseFloat(txtQty.value) * parseFloat(txt_ItemRate.valus);
                        }
                        }
                        else
                        {
                        txtQty.disabled=false;
                        txt_BaseQty.disabled=false;
                        }
                        txtRate.value=custRound(txtRate.value,RatePrecision);
                        txt_ItemRate.value=custRound(txt_ItemRate.value,RatePrecision);
                        fnreplacezero(txtRate);
                        fnreplacezero(txtQty);
                        fnreplacezero(txtAmount);
                        fnreplacezero(txt_ItemRate.value);
//                        txt_BaseQty.disabled=true;
//                        txt_BaseRate.disabled=true;                           
                       
                           ctrlColor();
                    }
                    
            }

function fnvalidatetax()
{

 fnElements();
 fnGetGridElements();
 var Taxtype;
 var strerrmsg = "";
  if(chk_Vat.checked == false && chk_GST.checked == false)
  {
  strerrmsg+="Selsct Is GST or Is Vat\n";
  }
   if (strerrmsg != "")
            {
                alert("Enter following details\n" + strerrmsg);
               //chk_GST.focus();
                return false;
            }
            else
            {    
            if (chk_Vat.checked == true)
                Taxtype = 1
            else if (chk_GST.checked == true)
                Taxtype =3
            else
                Taxtype =0
                txt_Param=document.getElementById(Gridctrlstr+"DDL_IsVat_webfnparam");
                txt_Param.value="," + Taxtype;
                return true;
            }
}

        function fnvalidatepartnumber()
        {
            fnElements();
            fnGetGridElements();        
            var strerrmsg = "";
            if (document.getElementById(pageCtrlStr + "usrctrlSupplier_id").value == "")
            {
                strerrmsg+="Supplier\n";       
            }
            if(cboPurchaseType.value=="2")
                if(trimAll(hid_CustomerID.value)=="" || trimAll(hid_CustomerID.value)=="0")
                    strerrmsg+="Customer\n";
            if (strerrmsg != "")
            {
                alert("Enter following details\n" + strerrmsg);
                if (document.getElementById(pageCtrlStr + "usrctrlSupplier_id").value == "")
                {
                    document.getElementById(pageCtrlStr + "usrctrlSupplier_txtsearch").focus();
                }
                return false;
            }
            else
            { 
            
                txt_Param = document.getElementById(Gridctrlstr + "txt_PONo_webfnparam");
                txt_Supplierid = document.getElementById(pageCtrlStr + "usrctrlSupplier_id");
                txt_Param.value=",'" + txt_Supplierid.value +"','"+ hid_id.value + "','" + txt_Date.value + "'";
                return true;
            
            }
           
        }
 
 
   function fnvalidateUOM()
    {   
       
        var strerrmsg="";
        fnElements();
        fnGetGridElements(); 
        
        if(document.getElementById(pageCtrlStr+"usrctrlSupplier_id").value == "")
            strerrmsg+="Supplier Name\n";
        
         if(trimAll(txtPartnumberid.value)=="")
            strerrmsg+="Part Number\n";     

        if(strerrmsg!="")
        {
//            document.getElementById(pageCtrlStr+"usrctrlSupplier_txtsearch").focus();                   
            alert("Enter Valid Data for.\n" +strerrmsg);
              window.setTimeout(function ()
              {
                   document.getElementById(Gridctrlstr+"txt_PartNumber_txtsearch").focus();    
               }, 0);            
            //txtPartnumber.focus();
//            document.getElementById(pageCtrlStr+"usrctrlSupplier_txtsearch").value="";
            return false;
        }
        else
        {
            txt_Param=document.getElementById(Gridctrlstr+"DDL_uom_webfnparam");
            txt_Param.value=",'" + txtItemId.value + "'"
            return true;
        }   
    }
    
    
 
   function fnFormatGrid()
        {
        
            var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
            var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
            var hidGridFormatOC=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormatOC");
      
              if(trimAll(hid_GridFormat.value)!="")
              {
                var strData =hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
                fnFormatIdeaGrid(ctrlstrgrid+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
              }
              
               if(trimAll(hidGridFormatOC.value)!="")
              {
                var strData =hidGridFormatOC.value //"4$C$0~5$U$1~8$C$1";
                fnFormatIdeaGrid(gridother + "GV_IdeaGrid", strData, 2);
              }
              
               var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
                if(hidActiveCtrlColorReQ.value=="1")

                fncolorgrid();
                ctrlColor();
                fn_SetCtrlColors();
                fnload(1);
                if(ddPOItem!=null)
                 if(ddPOItem.length==2)
                {
                fnSelectItem(2);
                 ddPOItem.focus();
                }
                
        }
        
        
        function fnvalidatepartnumberCHK(poIndex)
        {
        fnElements();
         fnGetGridElements();    
                                 
     var strerrmsg = "";
     
      if(document.getElementById(pageCtrlStr+"usrctrlSupplier_id").value == "")
      {
        strerrmsg+="Supplier\n";       
      }
      
      if(cboPurchaseType.value=="2")
      {
      if(document.getElementById(Gridctrlstr+"txt_PONo_id").value == "")
        {
            strerrmsg+="Purchase Order No\n";  
        }
      }
        if(cboPurchaseType.value=="2")
            if(trimAll(hid_CustomerID.value)=="" || trimAll(hid_CustomerID.value)=="0")
                strerrmsg+="Customer\n";

       if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        
        if(document.getElementById(pageCtrlStr+"usrctrlSupplier_id").value == "")
        {
        document.getElementById(pageCtrlStr+"usrctrlSupplier_txtsearch").focus();
        }
        else
        {
        
        if(document.getElementById(Gridctrlstr+"txt_PONo_id").value == "")
        {  
            txtPONO.value=""; 
            document.getElementById(Gridctrlstr+"txt_PONo_txtsearch").focus();
        }
        }
        return false;
    }
    else
    {       
       if (poIndex==1)
       {
        txt_Param=document.getElementById(Gridctrlstr+"dd_POItem_PODetailId_webfnparam");
        txt_Supplierid=document.getElementById(pageCtrlStr+"usrctrlSupplier_id");
        txtPONO=document.getElementById(Gridctrlstr+"txt_PONo_txtsearch");
        txt_Param.value=",'" + txtPONO.value +"',"+ txt_Supplierid.value +","+ hid_id.value;
      
//                              var Itemcode = new Array();
//                               var strtxt=txtPONO.value;
//                               Itemcode = strtxt.split("/");
//                               txtPONO.value = Itemcode[0]; 
      
        return true;
        }
        if (poIndex==2)
        {
        txt_Param=document.getElementById(Gridctrlstr+"txt_Item_webfnparam");
        txt_Supplierid=document.getElementById(pageCtrlStr+"usrctrlSupplier_id");
        txtPONO=document.getElementById(Gridctrlstr+"txt_PONo_txtsearch");
        txt_Param.value=",'" + txtPONO.value +"',"+ txt_Supplierid.value +","+ hid_id.value+","+cbo_Against.value;
        return true;
        }
       }
  }
  
function fnvalidateItemSelection()
{
    fnElements();
    fnGetGridElements();        
    var strerrmsg = "";

    if(document.getElementById(pageCtrlStr+"usrctrlSupplier_id").value == "")
    {
        strerrmsg+="Supplier\n";       
    }

    if(document.getElementById(Gridctrlstr+"txt_PONo_id").value == "")
    {
        strerrmsg+="Purchase Order No\n";  
    }

    if(cboPurchaseType.value=="2")
        if(trimAll(hid_CustomerID.value)=="" || trimAll(hid_CustomerID.value)=="0")
            strerrmsg+="Customer\n";

    if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);

        if(document.getElementById(pageCtrlStr+"usrctrlSupplier_id").value == "")
        {
            document.getElementById(pageCtrlStr+"usrctrlSupplier_txtsearch").focus();
        }
        else
        {
            if(document.getElementById(Gridctrlstr+"txt_PONo_id").value == "")
            {  
                txtPONO.value=""; 
                document.getElementById(Gridctrlstr+"txt_PONo_txtsearch").focus();
            }
        }
        return false;
    }
    else
    {       
        txt_Param=document.getElementById(Gridctrlstr+"txt_Item_webfnparam");
        txt_Supplierid=document.getElementById(pageCtrlStr+"usrctrlSupplier_id");
        txtPONO=document.getElementById(Gridctrlstr+"txt_PONO_txtsearch");
        txt_Param.value=",'" + txtPONO.value +"',"+ txt_Supplierid.value +","+ hid_id.value;
        return true;
    }
}
    
function fnPacking()
{
    fnGetGridElements();
    if(trimAll(txt_Packing.value)=="0")
        txt_Packing.value="";

    if(trimAll(txt_Packing.value)!="")
        txt_Packing.value=parseInt(txt_Packing.value);

    if(fnIsValidNumber(txt_Packing.value)==false)
        txt_Packing.value=""; 
}
            
function fnSerialnoPopup()
{
    fnGetGridElements();
    var strerrmsg = "";

    if(trimAll(txt_Packing.value)=="0")
        txt_Packing.value="";

    if(trimAll(txtQty.value)=="0")
        txtQty.value="";

    if(trimAll(txtPartnumberid.value)=="")
        strerrmsg+="Part Number\n";

    if(trimAll(txtQty.value)=="")
        strerrmsg+="Quantity \n";                   

    if(trimAll(txt_Packing.value)=="")
        strerrmsg+="Packing \n";                   
     else
    {        
     if(fnIsValidNumber(txt_Packing.value)==false)
         strerrmsg+="Packing \n";
     else
       {
          if(trimAll(txt_SerialNoType.value)!=0)
           {
             if(trimAll(txt_SerialNoType.value)==2)
              {
               if(parseFloat(trimAll(txt_Packing.value))<=0)
                strerrmsg+="Packing \n";
              }               
           }
       }    
    } 
    
    if(trimAll(txt_SerialNoType.value)=="0")
        strerrmsg+="This Item not valid for Serial No \n";

    if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);        
        return false;
        document.getElementById(Gridctrlstr+"btn_SerialNo").focus();
        txt_Packing.focus();
    }
    else
    {
        HidPOQty.value=txtQty.value;
        HidPOPack.value=txt_Packing.value;
//      HidPOScale.value=txtUOMScale.value;
        HidItemID.value=txtItemId.value;
        HidPODetailID.value=ddPOItemid.value;
        HidPartNumber.value=txtPartnumber.value;
        
//        if(hid_RowStatus.value!="1")
//        {
//        window.showModalDialog("../General/SnoFileUploader.aspx?SessNam=PurReciptSNoAry","#1","dialogHeight:200px; dialogWidth:300px;"+"edge: Raised; center: Yes;" + "help: No; resizable: Yes; status: No;");
//        }                   
        postBackHiddenField(ctrlBasestr+"HidSerialNo");
        return true;
    }
}
function fnSnoAdd()
{
    fnGetGridElements();
    var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
    var strerrmsg="";
    var txtSerialNoQty="0.00";
                 
    if (grdSerialNo != null)
    {
        for(inti=0;inti<=grdSerialNo.rows.length-2;inti++)
        {
            if((inti + 2) < 10)
                strPrefix = "grdSerialNo_ctl0";
            else
                strPrefix="grdSerialNo_ctl";

            txt_SnoQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtQuantity");
            txtSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtSerialNo");
            txtSerialNoQty=parseFloat(txtSerialNoQty)+parseFloat(txt_SnoQty.value);
            
            if(trimAll(txtSerialNo.value)=="")
                    strerrmsg+= "SerialNo should not be Empty \n";
                    
            if(trimAll(txt_SnoQty.value)=="")
                    strerrmsg+= "Quantity should not be Empty \n";
            
            if (txtSerialNo.value =="")
            {
                alert("Enter SerialNo details\n" + strerrmsg);
                return false;
            }
        }
        
        txtQty.value = txtSerialNoQty;
        txt_Packing.value = grdSerialNo.rows.length -1 
    }
    
    if(fnChange(2)==true)
    {
        HidSerialFlag.value="1";
        postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd"); 
    }
    else
    {
        return false;
    }
}
    
function fnSnoAfterQty()
{
    fnGetGridElements();
    fnElements();
    txtQty.value=HidAllowedPOQty.value;
    txt_Packing.value=HidPackCount.value;
}
function fnSnoAddClear()
{
    pnlSerialNo=document.getElementById(ctrlBasestr+"pnlSerialNo");
    pnlSerialNo.style.display="none";
    postBackHiddenField(ctrlBasestr+"HidSNoSessionClear"); 
}
function fnBatch()
{
//        fnGetGridElements();
//        strerrmsg = ""
//        if(trimAll(txt_SerialNoType.value)=="1")
//            strerrmsg ="This Item is not a Batch Item";

//        if (strerrmsg != "")
//        {
//            alert("Enter following details\n" + strerrmsg);
//            return false;
//        }
//        else
//        {
//            return true;
//        }
}
// -- New Part Number Related Ctrl -- //    
function fnReturnItemStock(result)
 {
  
    fnElements();
    lblItemStock.innerText ="";
    var stritemdet = result;
    var stritems = stritemdet.split("^");
    for (i = 0; i <= stritems.length - 1; i++) 
    {
        lblItemStock.innerText = lblItemStock.innerText + "\n" + stritems[i];
    }
    btnCancel.style.display = "table-cell";
    btnOk.style.display = "table-cell";
}
function fnPartnoSelect(flagIndex) {

    fnGetGridElements();
    fnElements();
    if (flagIndex == 0) 
    {
        strParam =fnconcat("itemcode" , OleDbTypeVarChar  ,hidOLDPartNumber.value,1);
        strParam +=fnconcat("BranchID" , OleDbTypeInteger, hid_branchid.value,1);
        strParam += fnconcat("Date", OleDbTypeDBDate, txt_Date.value, 0);
        fnCallWS("TN_PurchaseReceipt_Service", strParam, "fn_GetItemData", "fn_RetItemDet")
    }
    else if (flagIndex == 1) 
    {
        txtPartnumberid.value = hidNewItemID.value;
        txtPartnumber.value = hidNewPartNumber.value;
        fnCallWS("SearchList", hidNewItemID.value, "fnGetPartno", fndirectresultNew)
//        strParam =fnconcat("itemcode" , OleDbTypeVarChar  ,hidNewPartNumber.value,1);
//        strParam +=fnconcat("BranchID" , OleDbTypeInteger, hid_branchid.value,1);
//        strParam +=fnconcat("Date" , OleDbTypeDBDate  ,txt_Date.value,0)
    }
    
    pnlPartNumber.style.display = "none";
    hidNewItemID.value = "";
    hidNewPartNumber.value = "";
    hidOLDItemID.value = "";
    hidOLDPartNumber.value = "";
}
// -- New Part Number Related Ctrl -- //

function fndirectresultNew(result) {

    fnGetGridElements();
    lblItemStock.innerText = "";
    var stritemdet = result;
    var stritems = stritemdet.split("^");
    if (stritems.length != 0) {
        txtPartnumber.value = stritems[1];
        txtPartnumberid.value = stritems[0];
        fnSelectItem(3);
    }
}
