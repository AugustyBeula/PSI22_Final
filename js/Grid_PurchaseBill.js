// JScript File
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_" ;
  var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
  var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";          
 
     var txtDCPurchaseID;
     var ddDCPurItemPurDetailId;
     var txtPartnumber;
     var txtItem;
     var txtItemId;
     var txtRate;
     var txtQty;
     var txt_uomid;
     var txtAmount;
     var lblMsg;
     var SelItem; 
     var txt_ChangeIndex;     
     var txt_DCNO;
     var txtItem;
     var txtPartnumberidno
     var txt_DCNO_txtsearch
     var txt_DCNO_id   
     var txt_DCPurchaseID        
     var txt_DCPurItem_PurDetailId
     var bolformreset = false
     var txt_PORef;
     var DDL_IsVat;
     var DDL_IsVat_id;
     var txt_Tax_id;
         
     var dd_uom;
     var dd_uomid;  
     var txt_BaseUomScale;  
     var txt_UomScale;
     var txtBaseRate;
     var txtBaseQty;
     var txtBaseuom;
     var txtBaseuomid;
     var hidUomConvesion;
                
     var txt_Service;
     var DDL_HSN;
     var DDL_HSN_id;
     var txt_CommodityID_id;
     
     var txt_Dic;
     var txt_DicAmount;  
     var txt_ItemRate;
     
function fnOpenPopUp()
     {
        fnGetGridElements()
            var strerrmsg="";
            
            if(fnRestrictSplChars()==false)
                return false;
                
            fnPageElements()
            
            if(trimAll(txt_SupplierID.value)=="") 
                strerrmsg+="Supplier Name \n"; 
                
            if(trimAll(txt_Date.value)=="") 
                strerrmsg+="Date \n";
            
             if(strerrmsg!="")
              { 
                alert("Enter Valid Data for.\n" +strerrmsg);
                document.getElementById(PagectrlBasestr+"usrctrlsupplier_txtsearch").focus();
                return false;
              }
        
       if(trimAll(txt_DCPurchaseID.value)=="") 
         { 
          if(trimAll(hidUomConvesion.value)=="1") 
              window.open("../Search/GN_PurBill_DCPopup_UsrCtrl.aspx?dtnm=SessPurBill&tgnm=sr_DCPurchase_PB1&dtfieldnm=DCPurItem_PurDetailId_id&pkfieldnm=IA25__dcpurchasedetailid&uomscale=IA10__Uomscale&dt=" + txt_Date.value + "&supid=" + txt_SupplierID.value + "&GUID=" + hidSessionId.value);
          else
              window.open("../Search/GN_PurBill_DCPopup_UsrCtrl.aspx?dtnm=SessPurBill&tgnm=sr_DCPurchase_PB&dtfieldnm=DCPurItem_PurDetailId_id&pkfieldnm=IA25__dcpurchasedetailid&uomscale=IA10__Uomscale&dt=" + txt_Date.value + "&supid=" + txt_SupplierID.value + "&GUID=" + hidSessionId.value);
         }
       else
         { 
           if(trimAll(hidUomConvesion.value)=="1") 
               window.open("../Search/GN_PurBill_DCPopup_UsrCtrl.aspx?dtnm=SessPurBill&tgnm=sr_DCPurchase_PB1&dtfieldnm=DCPurItem_PurDetailId_id&pkfieldnm=IA25__dcpurchasedetailid&uomscale=IA10__Uomscale&dt=" + txt_Date.value + "&supid=" + txt_SupplierID.value + "&DCNoid=" + txt_DCPurchaseID.value + "&GUID=" + hidSessionId.value);
           else
               window.open("../Search/GN_PurBill_DCPopup_UsrCtrl.aspx?dtnm=SessPurBill&tgnm=sr_DCPurchase_PB&dtfieldnm=DCPurItem_PurDetailId_id&pkfieldnm=IA25__dcpurchasedetailid&uomscale=IA10__Uomscale&dt=" + txt_Date.value + "&supid=" + txt_SupplierID.value + "&DCNoid=" + txt_DCPurchaseID.value + "&GUID=" + hidSessionId.value);
         }
     }





 function fnGetGridElements()
         {
          
                    txtDCPurchaseID=document.getElementById(Gridctrlstr+"txt_DCPurchaseID");
                    ddDCPurItemPurDetailId=document.getElementById(Gridctrlstr+"dd_DCPurItem_PurDetailId");
                    txtPartnumber=document.getElementById(Gridctrlstr+"txt_Partnumber");
                    txtItem=document.getElementById(Gridctrlstr+"txt_Item");
                    txtItemId=document.getElementById(Gridctrlstr+"txt_ItemId");
                    txtRate=document.getElementById(Gridctrlstr+"txt_Rate");
                    txtQty=document.getElementById(Gridctrlstr+"txt_Qty");
                    txtuomid=document.getElementById(Gridctrlstr+"txt_uomid");
                    txtAmount=document.getElementById(Gridctrlstr+"txt_Amount");
                    txt_ChangeIndex=document.getElementById(ctrlSecondstr+"txtChangeIndex");                    
                    txt_DCNO=document.getElementById(Gridctrlstr+"txt_DCNO_id");
                    txt_UomScale=document.getElementById(Gridctrlstr+"txt_UomScale");
                    txtItem=document.getElementById(Gridctrlstr+"txt_Item");
                    txtPartnumberidno   =document.getElementById(Gridctrlstr+"DDL_PNNO_id");
                    txt_CR=document.getElementById(Gridctrlstr+"txt_CR");
                    txt_DCNO_txtsearch  =document.getElementById(Gridctrlstr+"txt_DCNO_txtsearch");
                    txt_DCNO_id  =document.getElementById(Gridctrlstr+"txt_DCNO_id");
                    txt_DCPurchaseID =document.getElementById(Gridctrlstr+"txt_DCPurchaseID");
                    txt_DCPurItem_PurDetailId=document.getElementById(Gridctrlstr+"txt_DCPurItem_PurDetailId");
                    txt_PORef=document.getElementById(Gridctrlstr+"txt_PORef");
                    
                   DDL_IsVat=document.getElementById(Gridctrlstr+"DDL_IsVat_txtsearch");
                   DDL_IsVat_id=document.getElementById(Gridctrlstr+"DDL_IsVat_id");
                   txt_Tax_id=document.getElementById(Gridctrlstr+"txt_TaxID");
                   
                   dd_uom=document.getElementById(Gridctrlstr+"DDL_uom_txtsearch");
                   dd_uomid=document.getElementById(Gridctrlstr+"DDL_uom_id");
                   
                   txt_BaseUomScale=document.getElementById(Gridctrlstr+"txt_BaseUomScale");
                   txtBaseRate=document.getElementById(Gridctrlstr+"txt_BaseRate");
                   txtBaseQty=document.getElementById(Gridctrlstr+"txt_BaseQty");
                   txtBaseuom=document.getElementById(Gridctrlstr+"txt_Baseuom");
                   txtBaseuomid=document.getElementById(Gridctrlstr+"txt_Baseuomid");
                   hidUomConvesion=document.getElementById(PagectrlBasestr+"hidUomConvesion");
                   
                   txt_Service=document.getElementById(Gridctrlstr+"txt_Service");
                   DDL_HSN=document.getElementById(Gridctrlstr+"DDL_HSN_txtsearch");
                   DDL_HSN_id=document.getElementById(Gridctrlstr+"DDL_HSN_id");
                   txt_CommodityID_id=document.getElementById(Gridctrlstr+"txt_CommodityID");
                   
                   txt_Dic = document.getElementById(Gridctrlstr + "txt_Dic");
                   txt_DicAmount = document.getElementById(Gridctrlstr + "txt_DicAmount");
                   txt_ItemRate =document.getElementById (Gridctrlstr +"txt_ItemRate");
                   
          }
          
         
          
         function fnGridValidate()
            {
       
                     var strerrmsg="";
                     fnGetGridElements();
                     fnGridBtnCtrl(false, ctrlstr);
                      
                      if(trimAll(txt_DCNO.value)=="") 
                        strerrmsg+="DCP No\n";
                        
                        if(trimAll(txtPartnumberidno.value)=="") 
                        strerrmsg+="Part Number\n";

                     if(trimAll(txtItem.value)=="") 
                        strerrmsg+="Item\n";
                        
                     if(trimAll(txtRate.value)=="") 
                        strerrmsg+="Rate\n";
                        
                     if(fnIsValidNumber(txt_ItemRate.value)==false)
                        txt_ItemRate.value="";
            
                      if(fnIsValidNumber(txt_ItemRate.value)==false)
                        txt_ItemRate.value="";
    
                      if(trimAll(txt_ItemRate.value)=="") 
                        strerrmsg+="Item Rate\n";
                        
                     if(trimAll(txtQty.value)=="") 
                        strerrmsg+="Qty\n";
                     
                     if(dd_uomid.value=="")
                        strerrmsg+="UOM\n";                             
                                 
                     if(trimAll(txtAmount.value)=="") 
                       strerrmsg+="Amount\n";
                      
                     if(trimAll(hidUomConvesion.value)=="1")
                     {
                     if(txtBaseuom.value=="")
                        strerrmsg+="Base UOM\n";
                        
                     if(trimAll(txtBaseQty.value)==""|| parseFloat(txtBaseQty.value)==0) 
                       strerrmsg+="Base Qty\n";
                       
                     if(trimAll(txtBaseRate.value)==""|| parseFloat(txtBaseRate.value)==0) 
                       strerrmsg+="Base Qty\n";  
                     }
                     
                       if (parseFloat (txt_Dic.value)>parseFloat(99.99))
                           {
                       strerrmsg+="Discount % Should beeee Less than 99.99\n";
                           }
                     
                      if (txt_Dic.value == "")
                        {
                         txt_Dic.value = 0;
                        
                        }
                         if (txt_DicAmount.value == "")
                        {
                         txt_DicAmount.value =0;
                      }
                      if(trimAll(DDL_IsVat.value)=="") 
                       strerrmsg+="Tax\n";
                       
                       if(trimAll(DDL_IsVat.value)!="") 
                     if(trimAll(DDL_IsVat_id.value)=="") 
                       strerrmsg+="Tax\n";
                       
                       if(trimAll(DDL_HSN.value)=="") 
                       strerrmsg+="HSN/SAC\n";
                       
                        if(trimAll(DDL_HSN.value)!="") 
                        if(trimAll(DDL_HSN_id.value)=="") 
                       strerrmsg+="HSN/SAC\n";
                        
                      if (strerrmsg=="")
                      {
                            if(parseFloat(txtRate.value)==0) 
                            strerrmsg+="Rate should be greater than zero\n";
                      }
                                       
                        if (strerrmsg=="")
                      {
                            if(parseFloat(txtQty.value)==0) 
                            strerrmsg+="Qty should be greater than zero\n";
                      }
                       
                      
                      
                    if(strerrmsg!="")
                        {
                        
                            fnreplacezero(txtRate);
                            fnreplacezero(txtQty);
                            fnreplacezero(txtAmount);
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            fnGridBtnCtrl(true, ctrlstr);
                            return false;
                        }
                    else
                    {
                            fnTruncateDecimal(txtAmount);
                            fnTruncateDecimal(txtRate);
                            if(parseFloat(txtQty.value)!=0)
                            txtQty.value=custRound(txtQty.value,txt_UomScale.value);
                        return true;
                    }
            }
        
        
    function fnChange(flag)
    {

        var strerrmsg="";
        fnGetGridElements();

        if(trimAll(txtRate.value)=="") 
          txtRate.value="0"

        if(trimAll(txtQty.value)=="") 
          txtQty.value="0"

        if(parseFloat(txtRate.value)!=0)
          txtRate.value=custRound(txtRate.value,RatePrecision);


       if(flag=="1")
    {
        if(fnIsValidNumber(txt_ItemRate.value)==false)
            txt_ItemRate.value="";
        
        if(trimAll(txt_ItemRate.value)=="") 
            strerrmsg+="item Rate Should be Greater than 0 \n"; 
             
        
        if(strerrmsg!="")
        {   
            txtBaseRate.value=0;
           // txtBaseQty.value="";
            txtAmount.value = parseFloat(txt_ItemRate.value) * parseFloat(txtQty.value);
            txt_ItemRate.value=0;
            txtRate.value=0;
            txt_DicAmount.value=0;
            fnreplacezero(txt_ItemRate);
            fnreplacezero(txtQty);
            fnreplacezero(txtBaseRate);
            fnreplacezero(txtBaseQty);
            fnreplacezero(txtAmount);
            fnreplacezero(txt_ItemRate);
            fnreplacezero(txtRate);
            fnreplacezero(txt_DicAmount);
            if(fnIsValidNumber(txtAmount.value)==false)
                txtAmount.value="";
            alert("Enter Valid Data for.\n" +strerrmsg);
            return false;
        }
        
        if(strerrmsg=="")
        {
           
            txt_ItemRate.value=custRound(txt_ItemRate.value,RatePrecision);
            txtQty.value=custRound(txtQty.value,txt_UomScale.value);
            txtRate .value=custRound(txt_ItemRate.value,RatePrecision);
            txtAmount.value =parseFloat(txt_ItemRate.value) * parseFloat(txtQty.value);
            if (txt_Dic.value >0)
            {
            var strDiscount = ((parseFloat(txt_ItemRate.value)* parseFloat (txtQty.value))*(parseFloat(txt_Dic.value)/parseFloat(100)))  
            txt_DicAmount.value =  strDiscount; 
            txt_DicAmount.value=custRound(txt_DicAmount.value,RatePrecision);
            txtAmount.value = (parseFloat(txt_ItemRate.value)*parseFloat (txtQty.value))- txt_DicAmount.value;
            txt_DicAmount.value=custRound(txt_DicAmount.value,RatePrecision)
            
            //txtBaseRate.value=txtAmount.value/txtBaseQty.value;
           // txtBaseRate.value= custRound(txtBaseRate.value,RatePrecision);
            
            } 
            else
            {
            txt_DicAmount.value=0;
            txt_Dic.value=0;
            txtAmount.value =parseFloat(txt_ItemRate.value) * parseFloat(txtQty.value);
            }
            txtAmount.value=custRound(txtAmount.value,RatePrecision);
            fnreplacezero(txt_ItemRate);
            fnreplacezero(txtQty);
            fnreplacezero(txtAmount);
            txt_CR.value="3";
            
            if(trimAll(txtRate.value)!="")
            {
            
                if(txtuomid.value == txtBaseuomid.value)
                {   
               // 
//                    txtBaseRate.value=custRound(txtRate.value,RatePrecision);
//                    txtBaseQty.value=custRound(txtQty.value,txt_BaseUomScale.value);
//                    fnreplacezero(txtBaseRate);
//                    fnreplacezero(txtBaseQty);
//                    txtBaseQty.disabled=true;
                    txtBaseQty.value=custRound(txtQty.value,txt_BaseUomScale.value);
                    if (txt_DicAmount.value >0)
                    {
                    txtBaseRate.value=txtAmount.value/txtBaseQty.value;
                    txtBaseRate.value=custRound(txtBaseRate.value,RatePrecision);
                    txtRate.value=txtAmount.value/txtQty.value;
                    txtRate.value=custRound(txtRate.value,RatePrecision);
                    }
                    else
                    {
                    txtBaseRate.value=custRound(txt_ItemRate.value,RatePrecision);
                    }
                    
                    fnreplacezero(txtBaseRate);
                    fnreplacezero(txtBaseQty);
                    txtBaseQty.disabled=true;
                }
                else
                {
                    if(txtBaseQty.value !=0)
                    {
                        txtBaseRate.value=txtAmount.value/txtBaseQty.value;
                        txtBaseRate.value=custRound(txtBaseRate.value,RatePrecision);
                        fnreplacezero(txtBaseRate);
                    }
                    else
                    {
                        txtBaseRate.value="0";
                    }
//                                    txtBaseQty.disabled=false;
//                                    txtBaseQty.value=0;
//                                    txtBaseRate.value=0;
                } 
            }  
            
            ctrlColor();
            if(fnIsValidNumber(txtAmount.value)==false)
                txtAmount.value="";
            return true;
        }
            
    }
        
       if(flag=="2")
    {  
      
        if(fnIsValidNumber(txtQty.value)==false)
            txtQty.value="";
        
        if(trimAll(txtQty.value)=="0") 
             strerrmsg+="Qty Should be Greater than 0 \n";
        
        if(strerrmsg!="")
        {
            txtBaseRate.value="";
            txtBaseQty.value="";
            txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
            fnreplacezero(txtRate);
            fnreplacezero(txtQty);
            fnreplacezero(txtBaseRate);
            fnreplacezero(txtBaseQty);
            fnreplacezero(txtAmount);
            if(fnIsValidNumber(txtAmount.value)==false)
                txtAmount.value="";
            alert("Enter Valid Data for.\n" +strerrmsg);
            return false;
        }
        if(strerrmsg=="")
        {
            txtRate.value=custRound(txtRate.value,RatePrecision);
            txtQty.value=custRound(txtQty.value,txt_UomScale.value);
            
            txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
           if (txt_Dic.value >0)
            {
            var strDiscount = ((parseFloat(txtRate.value)* parseFloat (txtQty.value))*(parseFloat(txt_Dic.value)/parseFloat(100))) 
            txt_DicAmount.value =  strDiscount; 
            txt_DicAmount.value=custRound(txt_DicAmount.value,RatePrecision);
            txtAmount.value = (parseFloat(txt_ItemRate.value)*parseFloat (txtQty.value))- txt_DicAmount.value;
            txt_DicAmount.value=custRound(txt_DicAmount.value,RatePrecision)
            txtBaseRate.value="";
            //txtBaseRate.value=txtAmount.value/txtBaseQty.value;
           // txtBaseRate.value= custRound(txtBaseRate.value,RatePrecision)
            } 
            else
            {
            txt_DicAmount.value=0;
            txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
            }
            txtAmount.value=custRound(txtAmount.value,RatePrecision);
            fnreplacezero(txtRate);
            fnreplacezero(txtQty);
            fnreplacezero(txtAmount);
            
            if(trimAll(txtQty.value)!="")
            {
                if(txtuomid.value == txtBaseuomid.value)
                    { 
                   // 
//                        txtBaseRate.value=custRound(txtRate.value,RatePrecision);
//                        txtBaseQty.value=custRound(txtQty.value,txt_UomScale.value);
//                        fnreplacezero(txtBaseRate);
//                        fnreplacezero(txtBaseQty);
//                        txtBaseQty.disabled=true;
                    if (txt_DicAmount.value >0)
                    {
                    txtBaseRate.value=txtAmount.value/txtQty.value;
                    txtBaseRate.value=custRound(txtBaseRate.value,RatePrecision);
                    txtRate.value=txtAmount.value/txtQty.value;
                    txtRate.value=custRound(txtRate.value,RatePrecision);
                    }
                    else
                    {
                        txtBaseRate.value=custRound(txtRate.value,RatePrecision);
                        }
                        txtBaseQty.value=custRound(txtQty.value,txt_UomScale.value);
                        fnreplacezero(txtBaseRate);
                        fnreplacezero(txtBaseQty);
                        txtBaseQty.disabled=true;
                    }
                else
                    {
                       txtBaseQty.disabled=false;
                       txtBaseQty.value=0;
                       txtBaseRate.value=0;
                    } 
            }  
            
            if(fnIsValidNumber(txtAmount.value)==false)
                txtAmount.value="";
                
//                if(txt_DicAmount.value =="")
//                txt_DicAmount.value=0;
//                
//                if(txt_Dic.value =="")
//                txt_Dic.value=0;
                
            return true;
        }
    }
        
       if(flag=="3")
    {
   // debugger
       if(fnIsValidNumber(txtRate.value)==false)
            txtRate.value="";
        
       if(trimAll(txtRate.value)=="") 
             strerrmsg+="Rate Should be Greater than 0 \n";
             
       if(fnIsValidNumber(txtQty.value)==false)
            txtQty.value="";
        
       if(trimAll(txtQty.value)=="") 
             strerrmsg+="Qty Should be Greater than 0 \n"; 
       
       if(fnIsValidNumber(txtBaseQty.value)==false)
            txtBaseQty.value="";
        
       if(trimAll(txtBaseQty.value)=="") 
             strerrmsg+="Base Qty Should be Greater than 0 \n";            
        
       if(strerrmsg!="")
        {
            txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
            txtBaseRate.value ="";
            txtBaseQty.value ="";
            fnreplacezero(txtRate);
            fnreplacezero(txtQty);
            fnreplacezero(txtBaseRate);
            fnreplacezero(txtBaseQty);
            fnreplacezero(txtAmount);
            if(fnIsValidNumber(txtAmount.value)==false)
                txtAmount.value="";
            alert("Enter Valid Data for.\n" +strerrmsg);
            return false;
        }
        
        if(strerrmsg=="")
        {
           //
            txtRate.value=custRound(txtRate.value,RatePrecision);
            txtQty.value=custRound(txtQty.value,txt_UomScale.value);
            txtBaseQty.value=custRound(txtBaseQty.value,txt_BaseUomScale.value);
            //txtAmount.value = parseFloat(txtRate.value) * parseFloat(txtQty.value);
          //  if (txt_Dic.value >0)
           // {
           // var strDiscount = ((parseFloat(txt_ItemRate.value)* parseFloat (txtQty.value))*(parseFloat(txt_Dic.value)/parseFloat(100))) 
           // txt_DicAmount.value =  strDiscount; 
           // txtAmount.value =(parseFloat(txtRate.value) * parseFloat(txtQty.value))-txt_DicAmount.value; 
           // txt_DicAmount.value=custRound(txt_DicAmount.value,RatePrecision)
            //txtBaseRate.value=txtAmount.value/txtBaseQty.value;
            //txtBaseRate.value= custRound(txtBaseRate.value,RatePrecision)
            //} 
            //else
           // {
           // txt_DicAmount.value=0;
           // txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
           // }
           // txtAmount.value=custRound(txtAmount.value,RatePrecision);
            if((txtuomid.value == txtBaseuomid.value)==true)
            {
            
            txtBaseRate.value=custRound(txtRate.value,txt_BaseUomScale.value);
            txtRate.value=custRound(txtRate.value,RatePrecision);
            }
            else
            {
            txtBaseRate.value =parseFloat(txtAmount.value) / parseFloat(txtBaseQty.value);
            txtBaseRate.value=custRound(txtBaseRate.value,txt_BaseUomScale.value);
            //txtRate.value=txtAmount.value/txtQty.value;
            //txtRate.value=custRound(txtRate.value,RatePrecision);
            }
            fnreplacezero(txtRate);
            fnreplacezero(txtQty);
            fnreplacezero(txtAmount);
            fnreplacezero(txtBaseQty);
            fnreplacezero(txtBaseRate);
            ctrlColor();
            if(fnIsValidNumber(txtAmount.value)==false)
                txtAmount.value="";
                
//                 if(txt_DicAmount.value =="")
//                txt_DicAmount.value=0;
//                
//                if(txt_Dic.value =="")
//                txt_Dic.value=0;
                
            return true;
        }
    }
      if(flag=="4")
    {     
        
              if ((txt_Dic.value > 0) && (txtRate.value > 0) &&(txtQty.value > 0)&&(txt_Dic.value !="") ==true)
             {
                 if(parseFloat(txt_Dic.value) > parseFloat(99.99))
                  {
                    strerrmsg="Discount % Should be less than 99.99"
                    txt_Dic.value = 0;
                    //return false;
                   }
                else
                   {
              // 
                       var strDiscount = ((parseFloat(txt_ItemRate.value)* parseFloat (txtQty.value))*(parseFloat(txt_Dic.value)/parseFloat(100))) 
                       txt_DicAmount.value =  strDiscount; 
                       txt_DicAmount.value=custRound(txt_DicAmount.value,RatePrecision);
                       txtAmount.value = (parseFloat(txt_ItemRate.value)*parseFloat (txtQty.value))- txt_DicAmount.value;
                       txt_DicAmount.value=custRound(txt_DicAmount.value,RatePrecision)
                       txtRate.value=txtAmount.value/txtQty.value;
                       txtRate.value=custRound(txtRate.value,RatePrecision);
                       txtAmount.value=custRound(txtAmount.value,RatePrecision);
               //txtBaseQty.value=custRound(txtQty.value,RatePrecision);
                      if (txtBaseQty.value > 0)
                          {
                           txtBaseRate.value=txtAmount.value/txtBaseQty.value;
                           txtBaseRate.value= custRound(txtBaseRate.value,RatePrecision)
                           txtRate.value=txtAmount.value/txtQty.value;
                           txtRate.value=custRound(txtRate.value,RatePrecision);
                           txtAmount.value=custRound(txtAmount.value,RatePrecision);
                         }
               
                     }
               }
        else
           {
          
           txt_DicAmount.value=0;
           txtRate.value=custRound(txt_ItemRate.value,RatePrecision);
           txtAmount.value=parseFloat(txtRate.value)*parseFloat (txtQty.value);
           if(txtBaseuomid.value==txtuomid.value)
           {
           txtBaseRate.value=custRound(txtRate.value,RatePrecision);
           }
           else
           {
           txtBaseRate.value=txtAmount.value/txtBaseQty.value;
           }
           
           if (txtRate.value >0 && txtQty.value > 0 ==true)  
             txtAmount.value =parseFloat(txtRate.value)*parseFloat (txtQty.value);
            else
               txtAmount.value="";
               txt_DicAmount.value="";
                }
                txtRate.value=custRound(txtRate.value,RatePrecision);
                txtBaseRate.value=txtRate.value;
                 txtAmount.value=custRound(txtAmount.value,RatePrecision);
                if (strerrmsg > "")
                {
                alert(strerrmsg);
                }
   
}   
        
    }
        
        
    function validatedcno()
    {
        fnPageElements()
        fnGetGridElements();

        if(document.getElementById(PagectrlBasestr+"usrctrlSupplier_id").value=="")
        {
            alert("Enter Supplier");
            usrctrlSupplier_txtsearch.focus();
            return false;

        }
        else
        {
            document.getElementById(Gridctrlstr+"txt_DCNO_webfnparam").value = "," + txt_SupplierID.value + "," + hidpb.value + ",'" + txt_Date.value + "'"
            // txt_PONO.disabled=true;
            return true;
        }

    }


function validatepartnumberno()
{
    fnPageElements()
    fnGetGridElements();
     var strerrmsg = "";
    
   if(trimAll(document.getElementById(PagectrlBasestr+"usrctrlSupplier_id").value)=="")
    {
        strerrmsg+="Enter Supplier\n";
    }
    
     if(trimAll(txt_DCNO_id.value)=="")
    {  
        strerrmsg+="Enter DCP Number\n";
    }
    
       if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
            if(trimAll(txt_SupplierID.value)=="")
            {
            usrctrlSupplier_txtsearch.focus();
            }
              else
            {
            if(trimAll(txt_DCNO_id.value)=="")
            {  
                
                txt_DCNO_txtsearch.focus();
            }
           }
        return false;
    }
    else
   {  
   document.getElementById(Gridctrlstr+"DDL_PNNO_webfnparam").value = ",'" + String(txt_DCNO_txtsearch.value) + "'," + txt_SupplierID.value + "," + hidpb.value 
   return true;
}
}
  

                
                 
function fnSelectItem(selIndex)
{

    fnGetGridElements();
    txt_ChangeIndex.value=selIndex;


    if(selIndex==1)
    {
        if(trimAll(txt_DCNO_id.value)=="")
        {  
        alert("Enter DC Purchase Number");
        return false;
        }
        else
        {
          txt_DCPurchaseID.value=txt_DCNO_id.value;
        }

    }

    if(selIndex==2)
    {
        if(trimAll(txt_DCNO_id.value)=="")
    {  
        alert("Enter DCP Number");
        return false;
    }
    ////////                            if(txtPartnumberidno.value=="")
    ////////                            {  
    ////////                                alert("Select Part Number");
    ////////                                return false;
    ////////                            }
    ////////                            fnPageElements();
    ////////            
    ////////                            if(trimAll(txt_SupplierID.value)=="") 
    ////////                                {  
    ////////                                alert("Select Supplier");
    ////////                                return false;
    ////////                            }
    ////////                
    ////////                            if(trimAll(txt_Date.value)=="") 
    ////////                              {  
    ////////                                alert("Select Date");
    ////////                                return false;
    ////////                            }
    else
    {
        //Nathan
        var PONOID = txtPartnumberidno.value;
        var PONOIDCode = PONOID.split(",")
        if (PONOIDCode.length > 1) {
            txt_PORef.value = PONOIDCode[2];
            //Nathan

            PurchaseBillService.GetDCItem_ItemsData(PONOIDCode[0], txt_Date.value, hidpb.value, fndirectresult);
        }
    }
    }

    if(selIndex==3) 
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

    if(selIndex==4) 
    {
    if(trimAll(dd_uomid.value)=="")
    {  
        alert("Enter UOM");
        return false;
    }
    else 
    {
        var Itemid = new Array();
        var strtxt=dd_uomid.value;
        Itemid = strtxt.split(",");

        document.getElementById(Gridctrlstr+"DDL_uom_txtsearch").value=dd_uom.value;
        document.getElementById(Gridctrlstr+"DDL_uom_id").value=Itemid[0];
        document.getElementById(Gridctrlstr+"txt_uomid").value=Itemid[0];
        document.getElementById(Gridctrlstr+"txt_UomScale").value=Itemid[1];
    }
    if(txtuomid.value != txtBaseuomid.value)
    {
        txtBaseQty.value="0";
        txtBaseRate.value="0";
        txtBaseQty.disabled=false;
    }
    else
    {
        txtBaseQty.value=document.getElementById(Gridctrlstr+"txt_Qty").value;
        txtBaseRate.value=document.getElementById(Gridctrlstr+"txt_Rate").value;
        txtBaseQty.disabled=true;
    }
    }
    
    if(selIndex==5) 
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
    
}
                 

function fndirectresult(result)
{ 
   fnPageElements()
   fnGetGridElements()
    
    var det = result.split("^")

    if (det.length > 0)
    {
        
        fnTruncateDecimal(document.getElementById(Gridctrlstr+"txt_Amount"));
        fnTruncateDecimal(document.getElementById(Gridctrlstr+"txt_Rate"));
        fnTruncateDecimal(document.getElementById(Gridctrlstr+"txt_Qty"));
        document.getElementById(Gridctrlstr+"txt_DCPurchaseID").value=det[1];
        document.getElementById(Gridctrlstr+"DDL_PNNO_txtsearch").value=det[2];                                  
        document.getElementById(Gridctrlstr+"txt_DCPurItem_PurDetailId").value=det[3];                 
        document.getElementById(Gridctrlstr+"txt_Item").value= det[4];                                 
        document.getElementById(Gridctrlstr+"txt_Itemid").value= det[5];                               
        document.getElementById(Gridctrlstr+"txt_DCPurBillDetailId").value= det[6];  
        document.getElementById(Gridctrlstr+"txt_ItemRate").value = det[7];                  
        document.getElementById(Gridctrlstr+"txt_Rate").value= txt_ItemRate.value;                                 
        document.getElementById(Gridctrlstr+"txt_Qty").value=det[9];
        document.getElementById(Gridctrlstr+"txt_uomid").value=det[13];                                 
        document.getElementById(Gridctrlstr+"txt_Amount").value=det[15];                                
        document.getElementById(Gridctrlstr+"DDL_IsVat_txtsearch").value=det[16]; 
        document.getElementById(Gridctrlstr+"DDL_IsVat_id").value=det[17];                              
        document.getElementById(Gridctrlstr+"txt_TaxID").value=det[17];                                 
        document.getElementById(Gridctrlstr+"txt_AllowDeletion").value=det[18];                         
        document.getElementById(Gridctrlstr+"txt_BaseUomScale").value=det[20];
        document.getElementById(Gridctrlstr+"txt_CR").value=det[21];

        document.getElementById(Gridctrlstr+"DDL_uom_txtsearch").value=det[11];
        document.getElementById(Gridctrlstr+"txt_Baseuom").value=det[12];
        document.getElementById(Gridctrlstr+"DDL_uom_id").value=det[13];
        document.getElementById(Gridctrlstr+"txt_UomScale").value=det[19];
        document.getElementById(Gridctrlstr+"txt_Baseuomid").value=det[14];
        document.getElementById(Gridctrlstr+"txt_isService").value=det[23] 
         document.getElementById(Gridctrlstr+"DDL_HSN_txtsearch").value=det[25] 
        document.getElementById(Gridctrlstr+"DDL_HSN_id").value=det[24]                              
        document.getElementById(Gridctrlstr+"txt_CommodityID").value=det[24]   
        
         if(det[13]==det[14])
             {
                 document.getElementById(Gridctrlstr+"txt_BaseQty").value=det[9];
             }
           else
             {
                 document.getElementById(Gridctrlstr+"txt_BaseQty").value=det[10];
             }
    }
    
    fnTruncateDecimal(document.getElementById(Gridctrlstr+"txt_Amount"));
    fnTruncateDecimal(document.getElementById(Gridctrlstr+"txt_Rate"));
    fnTruncateDecimal(document.getElementById(Gridctrlstr+"txt_Qty"));
    fnTruncateDecimal(document.getElementById(Gridctrlstr+"txt_BaseQty"));
    
    document.getElementById(Gridctrlstr+"txt_Rate").value =custRound(document.getElementById(Gridctrlstr+"txt_Rate").value,2)
    document.getElementById(Gridctrlstr+"txt_Qty").value = custRound(document.getElementById(Gridctrlstr+"txt_Qty").value,document.getElementById(Gridctrlstr+"txt_UomScale").value)
    document.getElementById(Gridctrlstr+"txt_BaseQty").value = custRound(document.getElementById(Gridctrlstr+"txt_BaseQty").value,document.getElementById(Gridctrlstr+"txt_BaseUomScale").value)
    var rt=document.getElementById(Gridctrlstr+"txt_Rate").value
    var qt=document.getElementById(Gridctrlstr+"txt_Qty").value 
    var amt = parseFloat(rt)*parseFloat(qt)
    var bqt=document.getElementById(Gridctrlstr+"txt_BaseQty").value    
    if(parseFloat(bqt)>0)
       var brt=((parseFloat(rt)*parseFloat(qt))/ parseFloat(bqt))  
    else
       var brt=0
    
    document.getElementById(Gridctrlstr+"txt_BaseRate").value=custRound(String(brt),2)
    document.getElementById(Gridctrlstr+"txt_Amount").value = custRound(String(amt),2)
    
    fnreplacezero(document.getElementById(Gridctrlstr+"txt_Amount"));
    fnreplacezero(document.getElementById(Gridctrlstr+"txt_Rate"));
    fnreplacezero(document.getElementById(Gridctrlstr+"txt_Qty"));
    fnreplacezero(document.getElementById(Gridctrlstr+"txt_BaseQty"));
    fnreplacezero(document.getElementById(Gridctrlstr+"txt_BaseRate"));
    fncolorgrid()
}



  function ctrlColor()
            {
                fnPageElements()
                 fnGetGridElements();
                var rateover = document.getElementById(PagectrlBasestr+"hidreateoverride"); 
                if(txt_CR.value=="1" )
                {
                    txt_ItemRate.className=ItemRateCtrl;
                    if(rateover.value=="1")
                        txt_ItemRate.disabled=false;
                    else
                        txt_ItemRate.disabled=true;
                }
                if(txt_CR.value=="3")
                {
                    txt_ItemRate.className=ChangedRateCtrl;
                    if(rateover.value=="1")
                        txt_ItemRate.disabled=false;
                    else
                        txt_ItemRate.disabled=true;
                }
                if(txt_CR.value=="2")
                {
                    txt_ItemRate.className=WithOutItemRateCtrl;
                    if(rateover.value=="1")
                        txt_ItemRate.disabled=false;
                    else
                        txt_ItemRate.disabled=true;
                }
            }
            
            function fncolorgrid()
            {
                fnPageElements()
                fnGetGridElements();
                gv_ID=document.getElementById(Pagectrlstr+"GV_IdeaGrid");
                if (gv_ID!= null)
                {
                    for(i=0;i<gv_ID.rows.length;i++)
                    {            

                        if (gv_ID.rows[i].cells[23].innerText == "1")
                            gv_ID.rows[i].cells[13].className=ItemRate;

                        if (gv_ID.rows[i].cells[23].innerText == "2")
                            gv_ID.rows[i].cells[13].className=WithOutItemRate;

                        if (gv_ID.rows[i].cells[23].innerText == "3")
                            gv_ID.rows[i].cells[13].className=ChangedRate ;
                    }
                    ctrlColor();
                    txtRate.style.cssClass="grid_color";
                }
            }



function clearboxes()
{
       document.getElementById(Gridctrlstr+"txt_DCPurchaseID").value="";
        document.getElementById(Gridctrlstr+"DDL_PNNO_txtsearch").value="";
        document.getElementById(Gridctrlstr+"txt_PORef").value="";
        document.getElementById(Gridctrlstr+"txt_DCPurItem_PurDetailId").value="";
        document.getElementById(Gridctrlstr+"txt_Item").value="";
        document.getElementById(Gridctrlstr+"txt_Itemid").value="";
        document.getElementById(Gridctrlstr+"txt_DCPurBillDetailId").value="";
        document.getElementById(Gridctrlstr+"txt_Rate").value="";
        document.getElementById(Gridctrlstr + "txt_Qty").value = "";
        document.getElementById(Gridctrlstr + "txt_ItemRate").value = "";
        document.getElementById(Gridctrlstr + "txt_Dic").value = "";
        document.getElementById(Gridctrlstr + "txt_DicAmount").value = "";
        document.getElementById(Gridctrlstr+"txt_uomid").value="";
        document.getElementById(Gridctrlstr+"txt_Amount").value="";
        document.getElementById(Gridctrlstr+"txt_TaxID").value="";
        document.getElementById(Gridctrlstr+"txt_AllowDeletion").value="";                         
        document.getElementById(Gridctrlstr+"txt_BaseUomScale").value="";
        document.getElementById(Gridctrlstr+"DDL_uom_txtsearch").value="";
        document.getElementById(Gridctrlstr+"DDL_uom_id").value="";
        document.getElementById(Gridctrlstr+"txt_UomScale").value="";
        document.getElementById(Gridctrlstr+"txt_BaseRate").value="";
        document.getElementById(Gridctrlstr+"txt_BaseQty").value="";
        document.getElementById(Gridctrlstr+"txt_Baseuom").value="";
        document.getElementById(Gridctrlstr+"txt_Baseuomid").value="";
        document.getElementById(Gridctrlstr+"DDL_IsVat_txtsearch").value="";
        document.getElementById(Gridctrlstr+"DDL_IsVat_id").value="";
        document.getElementById(Gridctrlstr + "DDL_HSN_txtsearch").value = "";
        document.getElementById(Gridctrlstr + "DDL_HSN_id").value = "";
        document.getElementById(Gridctrlstr + "txt_CommodityID").value = "";
}

function fnFormatGrid()
        {
        
            var hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
            var hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
            var hidGridFormatOC=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormatOC");
      
              if(trimAll(hid_GridFormat.value)!="")
              {
                var strData =hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
                fnFormatIdeaGrid(ctrlstr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
              }
              
                 if(trimAll(hidGridFormatOC.value)!="")
              {
                var strData =hidGridFormatOC.value //"4$C$0~5$U$1~8$C$1";
                fnFormatIdeaGrid(pageCtrlStroc+"GV_IdeaGrid",strData,2);
              }
              
             assigndate()
               var hidActiveCtrlColorReQ =document.getElementById(PagectrlBasestr +"FocusColoring1_hid_ActiveCtrlColorReQ");
               if(hidActiveCtrlColorReQ.value=="1")
                fn_SetCtrlColors();
                fncolorgrid();
                ctrlColor();
                fndisplaytaxsum();
                fnload(1);
        }
        
       function fndisplaytaxsum()
        {
            var gvtax=document.getElementById(PagectrlBasestr+"gvtax")
            
            if(gvtax!=null)
            {
                document.getElementById(PagectrlBasestr+"pnltaxsum").style.display="table-cell"
            } 
            else
            {
                document.getElementById(PagectrlBasestr+"pnltaxsum").style.display="none"
            }
        }
        
        
function assigndate()
 {
    fnPageElements();
       
    if(bolformreset == true )
    {
        txt_Date.value = hid_Date.value;
        txt_SuppDate.value =hid_Date.value;
    }
    bolformreset = false
 }
 
function fnvalidatetax()
{   
 fnPageElements();
 fnGetGridElements();
 var Taxtype;
 var strerrmsg = "";
  if(chkisvat.checked == false && chk_GST.checked == false)
  {
  strerrmsg+="Select Is GST or Is Vat\n";
  }
   if (strerrmsg != "")
            {
                alert("Enter following details\n" + strerrmsg);
               //chk_GST.focus();
                return false;
            }
            else
            {    
            if (chkisvat.checked == true)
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