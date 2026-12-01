// JScript File
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_" ;
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
  var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
  var txtPartnumber;
  var txtItem;
  var ddSOItem;
  var txtItemId;
  var txtRate;
  var txtQty;
  var txtuom;
  var txtuomid;
  var txtAmount;
  var txtSOID;
  var txtSONO;
  var lblMsg;
  var SelItem; 
  var txt_ChangeIndex;
  var txt_CDisPer;
  var txt_IDisPer;
  var txt_SalRate;
  var txtUOMScale;     
  var txtPartnumberid;
  var txt_CR;
  var txtSODetailid;
  var txtSONOid;
  var ddSOItemid;
  var txt_Packing;
   var btn_Packing;
  var txt_SerialNoType;
  var HidAllowedSoQty;
  var HidSoPack;
  var hid_RowEdit;
  var hidShowAllItems;
  var HidSerialFlag;
  var chkShowAllBatch;
  var HidSerialFlag;
  var txt_SerialNoName;
  var hid_RowStatus;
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
  
  var txt_Service;
  var txt_Description;
var txt_Item;
 var txt_ItemID;
function fnGeneral()
{
   fnload(1);

}
    function fngridElements()
    {

        txtSONO=document.getElementById(Gridctrlstr+"txt_SONO_txtsearch");
        txtSONOid=document.getElementById(Gridctrlstr+"txt_SONO_id");
        txtSOID=document.getElementById(Gridctrlstr+"txt_SOID");
        ddSOItem=document.getElementById(Gridctrlstr+"dd_SOItem_SODetailId_txtsearch");
        ddSOItemid=document.getElementById(Gridctrlstr+"dd_SOItem_SODetailId_id");
        txtSODetailid=document.getElementById(Gridctrlstr+"txt_SOItem_SODetailId_Id");
        txtPartnumber = document.getElementById(Gridctrlstr + "txt_PartNumber_txtsearch");
        txtPartnumberid = document.getElementById(Gridctrlstr + "txt_PartNumber_id");
        
//        txtItem=document.getElementById(Gridctrlstr+"txt_Item");
        txtItemId = document.getElementById(Gridctrlstr + "txt_Itemid");
        txt_Item=document.getElementById(Gridctrlstr+"txt_Item_txtsearch");
        txt_ItemID=document.getElementById(Gridctrlstr+"txt_Item_id");
                       
        
        txtRate=document.getElementById(Gridctrlstr+"txt_Rate");
        txtQty=document.getElementById(Gridctrlstr+"txt_Qty");
        txtuom=document.getElementById(Gridctrlstr+"txt_uom");
        txtuomid=document.getElementById(Gridctrlstr+"txt_uomid");
        txtAmount=document.getElementById(Gridctrlstr+"txt_Amount");
        txt_IDisPer=document.getElementById(Gridctrlstr+"txt_IDisPer");
        txt_CDisPer=document.getElementById(Gridctrlstr+"txt_CDisPer");
        txt_SalRate=document.getElementById(Gridctrlstr+"txt_SalRate");
        txtUOMScale=document.getElementById(Gridctrlstr+"txt_UOMScale");
        txt_ChangeIndex=document.getElementById(ctrlSecondstr+"txtChangeIndex");
        cbo_Against=document.getElementById(pageCtrlBaseStr+"cboAgainst");
        txt_CR=document.getElementById(Gridctrlstr+"txt_CR");
        txt_Packing=document.getElementById(Gridctrlstr+"txt_Packing");
        txt_SerialNoType=document.getElementById(Gridctrlstr+"txt_SerialNoType");
        txt_SerialNoName=document.getElementById(Gridctrlstr+"txt_SerialNoName");
        HidAllowedSoQty=document.getElementById(pageCtrlBaseStr+"HidAllowedSoQty");
        HidSoPack=document.getElementById(pageCtrlBaseStr+"HidSoPack");
        hid_RowEdit=document.getElementById(pageCtrlBaseStr+"hid_RowEdit");
        hidShowAllItems=document.getElementById(pageCtrlBaseStr+"hidShowAllItems");
        HidSerialFlag=document.getElementById(pageCtrlBaseStr+"HidSerialFlag");
        chkShowAllBatch=document.getElementById(pageCtrlBaseStr+"chkShowAllBatch");
        hid_RowStatus=document.getElementById(pageCtrlBaseStr+"hid_RowStatus");
        // -- New Part Number Related Ctrl -- //    
        pnlPartNumber = document.getElementById(pageCtrlBaseStr + "pnlPartNumber");
        lblItems = document.getElementById(pageCtrlBaseStr + "lblItems");
        lblItemStock = document.getElementById(pageCtrlBaseStr + "lblItemStock");
        hidNewItemID = document.getElementById(pageCtrlBaseStr + "hidNewItemID");
        hidNewPartNumber = document.getElementById(pageCtrlBaseStr + "hidNewPartNumber");
        hidOLDItemID = document.getElementById(pageCtrlBaseStr + "hidOLDItemID");
        hidOLDPartNumber = document.getElementById(pageCtrlBaseStr + "hidOLDPartNumber");
        hidStockFlag = document.getElementById(pageCtrlBaseStr + "hidStockFlag");
        btnCancel = document.getElementById(pageCtrlBaseStr + "btnCancel");
        btnOk = document.getElementById(pageCtrlBaseStr + "btnOk");
        // -- New Part Number Related Ctrl -- //  
        
        txt_Service = document.getElementById(Gridctrlstr+"txt_Service");
        txt_Description=document.getElementById(Gridctrlstr+"txt_Description");
        btn_Packing=document.getElementById(Gridctrlstr+"btn_SerialNo");
    }
          
        
         function fnGridValidate()
    {
             
             var strerrmsg="";
             var txtSerialNoQty="0.00";
             fngridElements();
             fnGridBtnCtrl(false, ctrlstr);
             lblMsg=document.getElementById("lblmsg");
             lblMsg.innerText ="";
             var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
           
             if(cbo_Against.value=="2")
               if(trimAll(txtSONOid.value)=="") 
                  strerrmsg+="SO No\n";
                        
             if(cbo_Against.value=="1")
               if(trimAll(txtPartnumber.value)=="") 
                  strerrmsg+="Part Number\n";
                        
                        
             if(trimAll(txtPartnumber.value)!="")    
               if(trimAll(txtPartnumberid.value)=="")
                   strerrmsg+="Part Number\n";    
                            
                        
             if((trimAll(txt_ItemID.value)=="") || (trimAll(txt_ItemID.value)=="0")) 
                   strerrmsg+="Item\n";
               
               var tc=txt_Description.value.length;
               if(tc>1000)
                  strerrmsg+="Item Description with in 1000 Characters\n";
                        
              if(trimAll(txtRate.value)=="") 
                   strerrmsg+="Rate\n";
                        
              if(trimAll(txtRate.value)!="")    
                 if(parseFloat(txtRate.value)=="0") 
                   strerrmsg+="Rate must be greater than zero\n";
                        
              if(parseFloat(txt_IDisPer.value)>0)           
               {
                 txt_IDisPer.value=custRound(txt_IDisPer.value,RatePrecision); 
                 if(fn2Decimal_2(trimAll(txt_IDisPer.value))==false)
                    strerrmsg+="Item Discount Should be 99.99\n";
                 }
                     
              if(parseFloat(txt_CDisPer.value)>0)           
               {
                  txt_CDisPer.value=custRound(txt_CDisPer.value,RatePrecision); 
                  if(fn2Decimal_2(trimAll(txt_CDisPer.value))==false)
                     strerrmsg+="Customer Discount Should be 99.99\n";
               }
                 
               if(trimAll(txtQty.value)=="") 
                  strerrmsg+="Qty\n";
                       
               if(trimAll(txtQty.value)!="")    
                  if(parseFloat(txtQty.value)==0) 
                    strerrmsg+="Qty must be greater than zero\n";
                    
//               if((txt_Packing.value=="") && (txt_SerialNoType.value!="0"))
//                strerrmsg+="pkg\n";
                    
               if(trimAll(txtAmount.value)=="") 
                    strerrmsg+="Amount\n";
                       
               if(trimAll(txt_IDisPer.value)>0 && trimAll(txt_CDisPer.value)>0) 
                    strerrmsg+="Give any one Discount \n";
                       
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
                            fnGridBtnCtrl(true, ctrlstr);
                            return false;
                        }
                    }
                }
                
                //Umai 28-Nov-2014 avoid pkg changes during insert mode
//                if(trimAll(hid_RowEdit.value)!="0")
//                { 
                    if(trimAll(txt_SerialNoType.value)!="0")
                    {
                        if (parseFloat(txtQty.value) != parseFloat(HidAllowedSoQty.value))
                           strerrmsg+="Qty must be match with SerialNo Qty\n";
                    
//                        if(trimAll(txt_SerialNoType.value)=="2")
//                        { 
                            if(parseFloat(txt_Packing.value)!=parseFloat(HidSoPack.value))
                                strerrmsg+="Pkg must be match with SerialNo Pkg\n"; 
//                        }
                    }
//                } 
                      
                fnreplacezero(txtRate);
                fnreplacezero(txtQty);
                fnreplacezero(txtAmount); 
                
                if(trimAll(txt_Packing.value)=="")
                    txt_Packing.value=0;
                   
                if(strerrmsg!="")
                {
                   alert("Enter Valid Data for.\n" +strerrmsg);
                   fnGridBtnCtrl(true, ctrlstr);
                   return false;
                }
                else {
                   HidSerialFlag.value="";
                   hid_RowEdit.value = "0";
                   fnTruncateDecimal(txtAmount);
                   fnTruncateDecimal(txtRate);
                   fnTruncateDecimal(txtQty);
                   fnTruncateDecimal(txt_IDisPer);
                   fnTruncateDecimal(txt_CDisPer);
                   txtQty.value=custRound(txtQty.value,txtUOMScale.value);
                   txtRate.value=custRound(txtRate.value,RatePrecision);
                   txtAmount.value=custRound(txtAmount.value,RatePrecision);
                   txt_SalRate.value=custRound(txt_SalRate.value,RatePrecision);
                   HidAllowedSoQty.value = "";
                   HidSerialFlag.value="";                   
                   return true; 
                   }
        }
        
        
        function fnChange()
        {
        
           var strerrmsg="";
           var txtUOMScale = document.getElementById(Gridctrlstr+"txt_UOMScale");
           fngridElements();
              if(trimAll(txtRate.value)=="") 
                        strerrmsg+="Rate\n";
                    else if(parseFloat(txtRate.value)!=0)
                       if(!fn2Decimal(txtRate.value))
                        strerrmsg+="Rate - 9999999.99 \n";
                    
                   if(trimAll(txtQty.value)=="") 
                        strerrmsg+="Qty\n";
                    else if(parseFloat(txtQty.value)!=0)
                      txtQty.value=custRound(txtQty.value,txtUOMScale.value);
                    
                     if(trimAll(txtQty.value)=="") 
                        strerrmsg+="Qty\n";
                    else if(parseFloat(txtQty.value)!=0)
                      txtQty.value=custRound(txtQty.value,txtUOMScale.value);
                        
                        
                        if(trimAll(strerrmsg)=="")
                        {
                            var salerate =(parseFloat(txtRate.value) - ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value)))
                            txt_SalRate.value=salerate;
                            txt_SalRate.value=custRound(txt_SalRate.value,RatePrecision);
                            txtAmount.value = (salerate - (salerate/100 * parseFloat(txt_CDisPer.value))) * parseFloat(txtQty.value)         
                        
                            
                        }
                             if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                           else{
                                   
                            fnreplacezero(txtRate);
                            fnreplacezero(txtQty);
                            fnreplacezero(txtAmount);  
                            fnreplacezero(txt_IDisPer);  
                            fnreplacezero(txt_CDisPer);  
                            fnreplacezero(txt_SalRate);     
//                             fnTruncateDecimal(txt_CDisPer);
//                             fnTruncateDecimal(txt_IDisPer); 
                        return true;
                        }
        }
        
        
        
        function fnChange(flage)
        {
            var strerrmsg="";
            fngridElements();
        
            if(flage=="1")
            {
                if(fnIsValidNumber(txtRate.value)==false)
                    txtRate.value="";
                    
                if(trimAll(txtRate.value)=="") 
                    strerrmsg +="Rate \n";
                
                if(fnIsValidNumber(txtRate.value)==false)
                {
                    txtRate.value="";
                    txt_SalRate.value="";
                    txtAmount.value="";
                }
                if(strerrmsg=="")
                    txt_CR.value="4";
            }
            if(flage=="2")
            {
                if(fnIsValidNumber(txtQty.value)==false)
                    txtQty.value="";

                if(trimAll(txtQty.value)=="") 
                    strerrmsg +="Qty \n";
            }
            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                return false;
            }
            if(strerrmsg=="")
            {
                txtRate.value=custRound(txtRate.value,RatePrecision);
                txtQty.value=custRound(txtQty.value,txtUOMScale.value);
                
                if(trimAll(txtRate.value)=="") 
                    txtRate.value="0.00"
                
                if(trimAll(txt_IDisPer.value)=="") 
                    txt_IDisPer.value="0.00"

                if(trimAll(txt_CDisPer.value)=="") 
                    txt_CDisPer.value="0.00"

                var salerate =(parseFloat(txtRate.value) - ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value)))
                salerate=(salerate - (salerate/100 * parseFloat(txt_CDisPer.value)))              
                txtAmount.value =   parseFloat(salerate) * parseFloat(txtQty.value)         
                txt_SalRate.value = salerate;
                txt_SalRate.value=custRound(txt_SalRate.value,RatePrecision);
                
                txtAmount.value =parseFloat(txt_SalRate.value) * parseFloat(txtQty.value);
                txtAmount.value=custRound(txtAmount.value,RatePrecision);
              
                fnreplacezero(txtAmount);
                fnreplacezero(txtRate);
                fnreplacezero(txt_SalRate);
                fnreplacezero(txt_IDisPer);
                fnreplacezero(txt_CDisPer);
                fnreplacezero(txtQty);       
                ctrlColor();
                if(fnIsValidNumber(txtAmount.value)==false)
                txtAmount.value="";
                return true;
            }
        }
        
        
        
////    function fnChange(flag)
////        {
////            var strerrmsg="";
////            fngridElements();
////            
////            
////              
////               if(trimAll(txtQty.value)=="") 
////                    txtQty.value="0.00"                        

////                if(trimAll(txt_IDisPer.value)=="") 
////                    txt_IDisPer.value="0.00"
//// 

////                if(trimAll(txt_CDisPer.value)=="") 
////                    txt_CDisPer.value="0.00"
////             
////               if(fnIsValidNumber(txt_IDisPer.value)==false || fnIsValidNumber(txt_CDisPer.value)==false)
////                {
////                    txt_CDisPer.value="";
////                    txt_IDisPer.value="";
////                    txt_SaleRate.value=txtRate.value;
////                    txtAmount.value="";
////                    return false;
////                }      
////                         
////                 if(fnIsValidNumber(txtQty.value)==false)
////                {
////                    txtQty.value="";
////                    txtAmount.value="";
////                    return false;
////                }   
////                
////                
////               
////                  if(fnIsValidNumber(txt_SalRate.value)==false)
////                {
////                  //  txt_SalRate.value="";
////                    txtAmount.value="";
////                    return false;
////                }
////              
////           
////             
////                    
////               
////                if(parseFloat(txtQty.value)!=0)
////                     txtQty.value=custRound(txtQty.value,txtUOMScale.value);
////                
////                 if(flag=="1")
////              {
////              if(trimAll(txtRate.value)=="") 
////                       txtRate.value="0";
////                    else if(parseFloat(txtRate.value)!=0)
////                       txtRate.value=custRound(txtRate.value,RatePrecision);
////               if(trimAll(txt_SalRate.value)=="") 
////                       txt_SalRate.value=txtRate.value;
////                    else if(parseFloat(txt_SalRate.value)!=0)
////                       txt_SalRate.value=custRound(txt_SalRate.value,RatePrecision);
////                 if(fnIsValidNumber(txtRate.value)==false)
////                {
////                    txt_SalRate.value=txtRate.value;
////                    return false;
////                }
////                      
////                       
////               }
////             if(flag=="2")
////               {     
////                   if(trimAll(txtQty.value)=="") 
////                      txtQty.value="0";
////                   if(trimAll(txtQty.value)==0) 
////                      strerrmsg+="Qty must be greater then zero\n";  
////                   if(parseFloat(txtQty.value)!=0)
////                     txtQty.value=custRound(txtQty.value,txtUOMScale.value);
////               
////               }
////              if(flag=="3")
////                {    
////                   if(trimAll(txt_CDisPer.value)=="") 
////                       txt_CDisPer.value="0";
////                    else if(parseFloat(txt_CDisPer.value)!=0)
////                       txt_CDisPer.value=custRound(txt_CDisPer.value,RatePrecision);
////                
////                 }
////               if(flag=="4")
////                {
////                 if(trimAll(txt_IDisPer.value)=="") 
////                       txt_IDisPer.value="0";
////                    else if(parseFloat(txt_IDisPer.value)!=0)
////                       txt_IDisPer.value=custRound(txt_IDisPer.value,RatePrecision);
////                      
////                 }      
////                     //   alert(strerrmsg);
////                     
////                        if(trimAll(strerrmsg)=="")
////                        {
////                          var salerate =(parseFloat(txtRate.value) - ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value))- ((parseFloat(txtRate.value)/100) * parseFloat(txt_CDisPer.value)))
////                        //  var salerate =(parseFloat(txtRate.value) - ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value)))
////                            txt_SalRate.value=(salerate - (salerate/100 * parseFloat(txt_CDisPer.value)));
////                            txtAmount.value = parseFloat(txt_SalRate.value) * parseFloat(txtQty.value)         
////                         } 
////                
////                
////                        
////                 if(trimAll(strerrmsg)=="")
////                 txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
////                    
////                    
////                txtRate.value=custRound(txtRate.value,RatePrecision);
////                txtAmount.value=custRound(txtAmount.value,RatePrecision);      
////                            
////                            
////                     fnreplacezero(txtRate);
////                     fnreplacezero(txtQty);
////                     fnreplacezero(txtAmount);  
////                     fnreplacezero(txt_IDisPer);  
////                     fnreplacezero(txt_CDisPer);  
////                     fnreplacezero(txt_SalRate);  
////                            
////                            
////                             if(strerrmsg!="")
////                        {
////                             txtRate.value=custRound(txtRate.value,RatePrecision);
////                             txtAmount.value=custRound(txtAmount.value,RatePrecision);
////                             txt_SaleRate.value=custRound(txtAmount.value,RatePrecision);
////                            alert("Enter Valid Data for.\n" +strerrmsg);
////                            return false;
////                        }
////                           else
////                           ctrlColor();
////                            if(fnIsValidNumber(txtAmount.value)==false)
////                            txtAmount.value="";
////                            
////                     fnreplacezero(txtRate);
////                     fnreplacezero(txtQty);
////                     fnreplacezero(txtAmount);  
////                     fnreplacezero(txt_IDisPer);  
////                     fnreplacezero(txt_CDisPer);  
////                     fnreplacezero(txt_SalRate);  
////                     return true;
////                             
////        }
////        


//  function fnChange(flag)
//        {
//        
//            var strerrmsg="";
//            fngridElements();
//           
//                 if(trimAll(txtRate.value)=="") 
//                    txtRate.value="";

//                if(fnIsValidNumber(txtRate.value)==false)
//                {
//                    txtRate.value="";
//                    txt_SalRate.value="";
//                    txtAmount.value="";
//                    return false;
//                }

//                if(fnIsValidNumber(txt_IDisPer.value)==false || fnIsValidNumber(txt_CDisPer.value)==false)
//                {
//                    txt_CDisPer.value="";
//                    txt_IDisPer.value="";
//                    txt_SalRate.value=txtRate.value;
//                    txtAmount.value="";
//                    return false;
//                }
//                if(fnIsValidNumber(txtQty.value)==false)
//                {
//                    txtQty.value="";
//                    txtAmount.value="";
//                    return false;
//                }   
//                if(trimAll(txtQty.value)=="") 
//                    txtQty.value="0.00"                        

//                if(trimAll(txt_IDisPer.value)=="") 
//                    txt_IDisPer.value="0.00"

//                if(trimAll(txt_SalRate.value)=="") 
//                    txt_SalRate.value="0.00"

//                if(trimAll(txt_CDisPer.value)=="") 
//                    txt_CDisPer.value="0.00"

//                if(parseFloat(txtQty.value)!=0)
//                    txtQty.value=custRound(txtQty.value,txtUOMScale.value);
//                    
//               
//                 var salerate =(parseFloat(txtRate.value) - ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value))- ((parseFloat(txtRate.value)/100) * parseFloat(txt_CDisPer.value)))
//                txtAmount.value =   parseFloat(salerate) * parseFloat(txtQty.value)         
//                txt_SalRate.value = salerate;
//                
//                txtRate.value=custRound(txtRate.value,RatePrecision);
//                txtAmount.value=custRound(txtAmount.value,RatePrecision);
//                txt_SalRate.value=custRound(txt_SalRate.value,RatePrecision);
// 
//                fnreplacezero(txtAmount);
//                fnreplacezero(txtRate);
//                fnreplacezero(txt_SalRate);
//                fnreplacezero(txt_IDisPer);
//                fnreplacezero(txt_CDisPer);
//                fnreplacezero(txtQty);      
//                
//              
//                fnTruncateDecimal(txt_SalRate);
//             
//                
//                
//                if(flag=="2")
//                {
//                txt_CR.value="4";
//                }
//                
//                        
//            if(strerrmsg!="")
//            {
//             txtRate.value=custRound(txtRate.value,RatePrecision);
//             txtAmount.value=custRound(txtAmount.value,RatePrecision);
//             txt_SalRate.value=custRound(txt_SalRate.value,RatePrecision);
//             alert("Enter Valid Data for.\n" +strerrmsg);
//            return false;
//            }
//            else
//            return true;
//        }
//   


    function fnChangeSaleRate()
   {
        fngridElements();
        txtRate.value = parseFloat(txt_SaleRate.value) + ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value));
        fnChange();
   }
                 
                 function fnSelectItem(selIndex)
                   {
                     
                       fnElements();
                       fngridElements();
                        txt_ChangeIndex.value=selIndex;

                        if(selIndex==1)
                        {
                         if(trimAll(txtSONO.value)=="")
                            {  
                                alert("Enter SO Number");
                                return false;
                            }
                            else
                                
//                                var SONOID = txtSONO.value;
//                                var SONOIDCode=SONOID.split("/")
//                                txtSONO.value=SONOIDCode[0];
                           //shan   postBackHiddenField(ctrlSecondstr+'HiddenSecondLevel');
                              return true;
                    
                         }
                         
                         if(selIndex==2)
                         {
                           if(trimAll(txtSONO.value)=="")
                            {  
                                alert("Enter SO Number");
                                return false;
                            }
                            else
                            {
//                                var SONOID = txtSONO.value;
//                                var SONOIDCode=SONOID.split("/")
//                                txtSONO.value=SONOIDCode[0];
                            }
                            if(ddSOItem.value=="-1")
                            {  
                                alert("Select an Item");
                                txtItem.value="";
                                txtRate.value="";
                                txtQty.value="";
                                txtuom.value="";
                                txtAmount.value="";
                                return false;
                            }
                    
                         }
                       if(selIndex==3)
                         {
 
                         if(trimAll(txtPartnumber.value)=="") 
                         {
                               alert("Enter Part Number");
                         }
                         else
                           {
                       // -- New Part Number Related Ctrl -- //            
                            var Itemcode = new Array();
                            var strtxt=txtPartnumber.value;
                            Itemcode = strtxt.split(",");
                            if (Itemcode.length > 1) {
                                txtPartnumber.value = Itemcode[0];
                                if (Itemcode[2] == txtPartnumberid.value) {
                                    var strParam = "";
                                    strParam = fnconcat("itemcode", OleDbTypeVarChar, Itemcode[0], 1);
                                    strParam += fnconcat("Date", OleDbTypeDBDate, txt_Date.value, 1);
                                    strParam += fnconcat("CustomerID", OleDbTypeInteger, txt_CustomerID.value, 1);
                                    fnCallWS("SalseDeliveryService", strParam, "fn_GetItemData", "fn_RetItemDet")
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
                                        strParam = txtPartnumberid.value + ',' + Itemcode[2];
                                        SearchList.fn_GetItemStock(strParam, fnReturnItemStock);
                                    }
                                }
                            }
                            // -- New Part Number Related Ctrl -- //    
                         }
                      } 
                      if(selIndex==4)
                         {
 
                          
                          if (trimAll(txt_ItemID.value) == "") {
                              alert("Enter Item");
                          }
                          else {
                              // -- New Part Number Related Ctrl -- //            

                              //                            if (Itemcode[2] == txt_ItemID.value)
                              //                             {
                              if (cbo_Against.value == 1) {
                                  var Itemcode = new Array();
                                  var strtxt = txt_Item.value;
                                  Itemcode = strtxt.split(",");
                                  if (Itemcode.length > 1) {
                                      txt_Item.value = Itemcode[0];
                                      var strParam = "";
                                      strParam = fnconcat("itemcode", OleDbTypeVarChar, Itemcode[1], 1);
                                      strParam += fnconcat("Date", OleDbTypeDBDate, txt_Date.value, 1);
                                      strParam += fnconcat("CustomerID", OleDbTypeInteger, txt_CustomerID.value, 1);
                                      fnCallWS("SalseDeliveryService", strParam, "fn_GetItemData", "fn_RetItemDet")
                                  }
                              }
                              else {
                                  txtSODetailid.value = txt_ItemID.value;
                                  strParam = fnconcat("SaleOrderDetailID", OleDbTypeInteger, txt_ItemID.value, 1);
                                  strParam += fnconcat("CustomerID", OleDbTypeInteger, txt_CustomerID.value, 1);
                                  strParam += fnconcat("CurrentDCSaleID", OleDbTypeInteger, hid_id.value, 0);
                                  fnCallWS("SalseDeliveryService", strParam, "fn_GetPurchasepartnoDet", "fn_RetPurchasepartnoDet")

                              }
                                  //                            }

                              
                          }
                      } 
                      
                      
                          
                        if(selIndex==2)
                         {
                        fngridElements();
                        var strtxt = ddSOItem.value;
                            //                        Itemcode = strtxt.split(":");
                            //                        var strParam="";
                            //                        txtSODetailid.value=Itemcode[1];
                            //                        txtPartnumber.value=Itemcode[0];
                            //                        txtPartnumberid.value=Itemcode[1];
                       // strParam =fnconcat("SaleOrderDetailID" , OleDbTypeInteger  ,txtSODetailid.value,1);
                       
                        txtSODetailid.value=ddSOItemid.value;
                        strParam =fnconcat("SaleOrderDetailID" , OleDbTypeInteger  ,ddSOItemid.value,1);
                        strParam +=fnconcat("CustomerID" , OleDbTypeInteger  ,txt_CustomerID.value,1);
                        strParam +=fnconcat("CurrentDCSaleID" , OleDbTypeInteger  ,hid_id.value,0);
                        fnCallWS("SalseDeliveryService",strParam,"fn_GetPurchasepartnoDet","fn_RetPurchasepartnoDet")
                   
                        }
                        
                          
                 }



     function fn_RetPurchasepartnoDet(result)
                  {
         
                   fngridElements();
                var stritemdet = result;
                var stritems = stritemdet.split("^");
               
                 if (stritems.length !=0)
                    {
                          //shan  txtSONO.value = stritems[0];
                            txtSONOid.value = stritems[0];
                            txt_Item.value = stritems[1];
                            txt_ItemID.value = stritems[2];
                            txtItemId.value = stritems[2];
                            txtRate.value = stritems[3];
                            txt_IDisPer.value = stritems[4];
                            txt_CDisPer.value = stritems[5];
                            txt_SalRate.value = stritems[6];
                            txtuom.value = stritems[7];
                            txtuomid.value = stritems[8];
                            txtUOMScale.value = stritems[11];
                            txtQty.value = custRound(stritems[9],stritems[11]);
                            txtAmount.value =stritems[10];
                            txt_CR.value =stritems[12];
                            txtSOID.value =stritems[0];
                            
                            txt_Packing.value=stritems[14];
                            txt_SerialNoType.value=stritems[15];
                            txt_SerialNoName.value=stritems[16];

                            ddSOItem.value=stritems[18]; 
                            ddSOItemid.value=stritems[2];
                            txtSODetailid.value=stritems[17];   
                            txt_Service.value=stritems[19];
                            txt_Description.value=stritems[20];   
                            if(stritems[19]==1)
                            {
                            //txtQty.value=1;
                           // txtQty.disabled=true;
                            if(txtRate.value > "0")
                            {
                            txtAmount.value=parseFloat(txtQty.value) * parseFloat(txtRate.value);
                            }
                            } 
                            else
                            {
                            txtQty.disabled=false;
                            }                                  
                            if(parseFloat(txtQty.value)!=0)
                            txtQty.value=custRound(txtQty.value,txtUOMScale.value);
                         
                            txtRate.value=custRound(txtRate.value,RatePrecision);
                            txtAmount.value=custRound(txtAmount.value,RatePrecision);
                            txt_SalRate.value=custRound(txt_SalRate.value,RatePrecision);
                            fnreplacezero(txtRate);
                            fnreplacezero(txtAmount);
                            fnreplacezero(txtQty);
                            fnreplacezero(txt_SalRate);
                            fnreplacezero(txt_CDisPer);
                            fnreplacezero(txt_IDisPer);
                            ctrlColor();
                            
                    }
                  
                  
                  }
                  




       
              function fn_RetItemDet(result)
            {
                fngridElements();
                var stritemdet = result;
                var stritems = stritemdet.split("^");
                var rateover = document.getElementById(ctrlBasestr+"hidreateoverride"); 
                var qtyover =  document.getElementById(ctrlBasestr+"hidqtyoverridable"); 
                 if (stritems.length !=0)
                    {
                        if(rateover.value=="0")
                        {       
                            txtRate.disabled=true;
                            txtRate.className="txtbox_bold";
                        } 
                        
//                          if(qtyover.value=="0")
//                        {       
//                            txtQty.disabled=true;
//                            txtQty.className="txtbox_bold";
//                        } 
                         
                        
                        
                        fnTruncateDecimal(txtRate);
                            
                                    
                             
                            txt_Item.value = stritems[0];
                            txt_ItemID.value = stritems[1];
                            txtItemId.value=stritems[1];
                            txtRate.value = stritems[2];
                            txt_IDisPer.value = stritems[3];
                            txt_CDisPer.value=stritems[4];
                            txt_SalRate.value=stritems[5];
                            txtuom.value = stritems[6];
                            txtuomid.value = stritems[7];
                            txtUOMScale.value = stritems[8];
                            txtQty.value = stritems[9];
                            txt_CR.value =stritems[10];
                            txt_Packing.value =stritems[11];
                            txt_SerialNoType.value=stritems[12];
                            txt_SerialNoName.value=stritems[13];
                            txtPartnumber.value=stritems[16];
                            txtPartnumberid.value=stritems[2];
                            txt_Service.value=stritems[14];
                            txt_Description.value=stritems[15];
                            
                            if(stritems[14]==1)
                            {
                           // txtQty.value=1;
                            //txtQty.disabled=true;
                            }
                            else
                            {
                            txtQty.disabled=false;
                            }
                    
                            txtSONO.value="0";
                            txtSONOid.value="0";
                            txtSOID.value="0";
                            txtAmount.value = parseFloat(txt_SalRate.value) * parseFloat(txtQty.value)  
                            txtRate.value=custRound(txtRate.value,RatePrecision);
                            txt_SalRate.value=custRound(txt_SalRate.value,RatePrecision);
                            txtAmount.value=custRound(txtAmount.value,RatePrecision);
                            txtQty.value=custRound(txtQty.value,txtUOMScale.value);
                            fnreplacezero(txtRate);
                            fnreplacezero(txtQty);
                            fnreplacezero(txt_IDisPer);
                            fnreplacezero(txt_CDisPer);
                            fnreplacezero(txtAmount);
                            fnreplacezero(txt_SalRate);
                            txtSONO.value=="0";
                            txtSOID.value=="0"; 
                            ddSOItem.value=="0";
                            txtSODetailid.value="0";
                            ctrlColor();
                    }
                    
            }




          function fnFormatGrid()
            {
                fngridElements();
                var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
                var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
                if(trimAll(hid_GridFormat.value)!="")
                      {
                        var strData =hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
                        fnFormatIdeaGrid(ctrlstr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
                      }
                var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
                if(hidActiveCtrlColorReQ.value=="1")

                fncolorgrid();
                ctrlColor();
                fn_SetCtrlColors();
                fnload(1);
                if(ddSOItem.length==2)
                {
                fnSelectItem(2);
                ddSOItem.focus();
                }
            }         
            
            
            
                function fncolorgrid()
             {

                gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                if (gv_ID!= null)
                {
                    for(i=0;i<gv_ID.rows.length;i++)
                    {            
                        if (gv_ID.rows[i].cells[20].innerText == "1")
                            gv_ID.rows[i].cells[10].className=CustomerRate;

                        if (gv_ID.rows[i].cells[20].innerText == "2")
                            gv_ID.rows[i].cells[10].className=ItemRate;

                        if (gv_ID.rows[i].cells[20].innerText == "3")
                            gv_ID.rows[i].cells[10].className=WithOutItemRate;

                        if (gv_ID.rows[i].cells[20].innerText == "4")
                            gv_ID.rows[i].cells[10].className=ChangedRate ;
                    }
                    fngridElements();
                    ctrlColor();
                    txtRate.style.cssClass="grid_color";
                }
          }
                  
                
//                 
                  function ctrlColor()
           {
                fngridElements();
                var rateover = document.getElementById(pageCtrlBaseStr+"hidreateoverride"); 
                txt_CR=document.getElementById(Gridctrlstr+"txt_CR");
                if(txt_CR.value=="1")
                {
                    txtRate.className=CustomerRateCtrl;
                    txt_IDisPer.value="";
                    txt_CDisPer.value="";
                    txt_IDisPer.disabled=true;
                    txt_CDisPer.disabled=true; //shan
                  //  txt_CDisPer.disabled=true;
                    txt_IDisPer.className="txtbox_bold";
                    txt_CDisPer.className="txtbox_bold";
                }
                if(txt_CR.value=="2" )
                {
                    txtRate.className=ItemRateCtrl;
                    if(rateover.value=="1")
                    {
                        if(txt_Service.value==1)
                        {
                        txt_IDisPer.disabled=false;
                        txt_CDisPer.disabled=false;
                        }
                        else
                        {
                        txt_IDisPer.disabled=false;
                        txt_CDisPer.disabled=false;
                        }
                        txt_IDisPer.className="txtbox";
                        txt_CDisPer.className="txtbox";
                    }
                    else
                    {
                        //txt_IDisPer.disabled=true;
                        //txt_CDisPer.disabled=true;
                        txtRate.disabled=true;
                        txtRate.className=ItemRateCtrl_Bold;
                        //txt_IDisPer.className="txtbox_bold";
                        //txt_CDisPer.className="txtbox_bold";
                    }
                }
                if(txt_CR.value=="4")
                {
                    txtRate.className=ChangedRateCtrl;
                    if(rateover.value=="1")
                    {
                         if(txt_Service.value==1)
                        {
                        txt_IDisPer.disabled=false;
                        txt_CDisPer.disabled=false;
                        }
                        else
                        {
                        txt_IDisPer.disabled=false;
                        txt_CDisPer.disabled=false;
                        }
                        txt_IDisPer.className="txtbox";
                        txt_CDisPer.className="txtbox";
                    }
                    else
                    {
//                        txt_IDisPer.disabled=true;
//                        txt_CDisPer.disabled=true;
                        txtRate.disabled=true;
                        txtRate.className=ChangedRateCtrl_Bold;
//                        txt_IDisPer.className="txtbox_bold";
//                        txt_CDisPer.className="txtbox_bold";
                    }
                }
                if(txt_CR.value=="3")
                {
                    txtRate.className=WithOutItemRateCtrl;
                    if(rateover.value=="1")
                    {
                        if(txt_Service.value==1)
                        {
                        txt_IDisPer.disabled=false;
                        txt_CDisPer.disabled=false;
                        }
                        else
                        {
                        txt_IDisPer.disabled=false;
                        txt_CDisPer.disabled=false;
                        }
                        txt_IDisPer.className="txtbox";
                        txt_CDisPer.className="txtbox";
                    }
                    else
                    {
//                        txt_IDisPer.disabled=true;
//                        txt_CDisPer.disabled=true;
                        txtRate.disabled=true;
                        txtRate.className=WithOutItemRateCtrl_Bold;
//                        txt_IDisPer.className="txtbox_bold";
//                        txt_CDisPer.className="txtbox_bold";
                    }
                }
           } 
                  
                  
            
            
            
            
// function fnCustomerSearch(flag)
//        {
//            if(flag==1)
//                window.open("../General/GN_CustomerPopup.aspx?pathflag=1"); 
//            if(flag==2)
//                window.open("../Masters/Customer.aspx?popup=1&custname=" + document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").value );
//            if(flag==3)
//                window.open("../Masters/Item.aspx?popup=1"); 
//        }
  
//        function fncustomerAssign(result)
//        {
//            fnElements();
//            var strCustomerid= result.split(":");
//            hid_customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
//            txt_CustomerID = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
//            txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
//            hid_customerid.value=strCustomerid[0];
//            txt_Customer.value=strCustomerid[1];
//            fncustomerselected();
//        }

//        function fncustomerselected()
//        {
//            fnclearCtrl();
//            document.getElementById(Gridctrlstr+"txt_SONO_txtsearch").value="";
//            document.getElementById(Gridctrlstr+"txt_SONO_id").value="";
//            document.getElementById(Gridctrlstr+"dd_SOItem_SODetailId_txtsearch").value="";
//            document.getElementById(Gridctrlstr+"dd_SOItem_SODetailId_id").value="";

//            fnElements();
//            if (gv_ID!=null)
//            {  
//                if (gv_ID.rows.length > 1)
//                {
//                     postBackHiddenField(ctrlBasestr+"hid_SessionClear");
//                    hid_customerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
//                    txt_CustomerID = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
//                }   
//                else
//                {
//                    hid_customerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
//                    txt_CustomerID = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
//                }
//            }
//            hid_customerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value; 
//            postBackHiddenField(ctrlBasestr+"hid_SessionClear");
//         //  fnclearCtrl();
//        }
//        
        
         function fnclearCtrl(flag)
            {
             fngridElements();

             if (flag == 1)
             {
                 txtSONO.value = "";
                 txtSONOid.value
             }                                      

                txtPartnumber.value = "";
                txtPartnumberid.value = ""
                ddSOItem.value = "";
                ddSOItemid.value = "";
                txtSODetailid.value = "";
                txt_Item.value="";
                txtItemId.value="0";
                txt_ItemID.value="0";
                txtRate.value="";
                txtQty.value="";
                txtuom.value="";
                txtuomid.value="0";
                txtAmount.value="";
                txtUOMScale.value="0";
                txt_CR.value="0";
                txt_IDisPer.value="";
                txt_SalRate.value="";
                txt_CDisPer.value="";
                hid_RowEdit.value = "0";
                txt_Packing.value="";
                txt_SerialNoName.value="";
                chkShowAllBatch.checked=false;
            }




function fnvalidatepartnumberItemCode(selIndex)
{


fnElements();
       fngridElements();                 
                                 
      var strerrmsg = "";
      
      if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
      {
        strerrmsg+="Customer\n";       
      }
      //umai
      if(cbo_StockPoint.value == "-1")
      {
        strerrmsg+="StockPoint\n";       
      }
      
      if (strerrmsg != "")
      {
         alert("Enter following details\n" + strerrmsg);
        if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
        document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
        return false;
      }
      else
      {    
      if (selIndex==1)
      {
//        txt_Param=document.getElementById(Gridctrlstr+"txt_PartNumber_webfnparam");
//        txt_Customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
//        txt_Param.value="," + txt_Customerid.value +","+ hid_id.value +",'"+txt_Date.value+"'";
        return true;
        }
        
        
        if (selIndex==2)
        {
       
                                    
     var strerrmsg = "";
     
      if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
      {
        strerrmsg+="Customer\n";       
      }
      
      if (cbo_Against.value==2){
      if(document.getElementById(Gridctrlstr+"txt_SONO_id").value == "")
        {
            strerrmsg+="Sales Order No\n";  
        }
      }
      
       if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        
        if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
        {
        document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
        }
        else
        {
        
        if(document.getElementById(Gridctrlstr+"txt_SONO_id").value == "")
        {
            document.getElementById(Gridctrlstr+"txt_SONO_txtsearch").focus();
        }
        }
        return false;
    }
    else
    {       
    
        txt_Param=document.getElementById(Gridctrlstr+"txt_Item_webfnparam");
        txt_Customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
        txtSONO=document.getElementById(Gridctrlstr+"txt_SONO_txtsearch")
        txt_Param.value=",'" + txtSONO.value +"',"+ txt_Customerid.value +","+ hid_id.value + "," +cbo_Against.value;
        return true;
   
    }
        
       
//            txt_Param=document.getElementById(Gridctrlstr+"txt_Item_webfnparam");
//        txt_Customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
//        txt_Param.value="," + txt_Customerid.value +","+ hid_id.value +",'"+txt_Date.value+"'";
       
        }
      }
}



     function fnvalidatepartnumber()
      {       
       fnElements();
       fngridElements();                 
                                 
      var strerrmsg = "";
      
      if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
      {
        strerrmsg+="Customer\n";       
      }
      //umai
      if(cbo_StockPoint.value == "-1")
      {
        strerrmsg+="StockPoint\n";       
      }
      
      if (strerrmsg != "")
      {
         alert("Enter following details\n" + strerrmsg);
        if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
        document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
        return false;
      }
      else
      {    
        txt_Param=document.getElementById(Gridctrlstr+"txt_SONO_webfnparam");
        txt_Customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
        txt_Param.value="," + txt_Customerid.value +","+ hid_id.value +",'"+txt_Date.value+"'";
        return true;
      }
      
      }
      
      
      
          function fnvalidatepartnumberCHK()
        {
         fnElements();
       fngridElements();        
         
                                 
     var strerrmsg = "";
     
      if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
      {
        strerrmsg+="Customer\n";       
      }
      
      if(document.getElementById(Gridctrlstr+"txt_SONO_id").value == "")
        {
            strerrmsg+="Sales Order No\n";  
        }
      
      
       if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        
        if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
        {
        document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
        }
        else
        {
        
        if(document.getElementById(Gridctrlstr+"txt_SONO_id").value == "")
        {
            document.getElementById(Gridctrlstr+"txt_SONO_txtsearch").focus();
        }
        }
        return false;
    }
    else
    {       
    
        txt_Param=document.getElementById(Gridctrlstr+"dd_SOItem_SODetailId_webfnparam");
        txt_Customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
        txtSONO=document.getElementById(Gridctrlstr+"txt_SONO_txtsearch")
        txt_Param.value=",'" + txtSONO.value +"',"+ txt_Customerid.value +","+ hid_id.value;
      
        return true;
   
    }
}

function fnvalidateItemDet()
{
    fnElements();
    fngridElements();        
                                 
    var strerrmsg = "";
     
    if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
    {
        strerrmsg+="Customer\n";       
    }
    
    if(cbo_Against.value=="2")
    if(trimAll(txtSONOid.value)=="") 
        strerrmsg+="Sales Order No\n";
    
    if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);

        if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
        {
            document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
        }
        else
        {
            if(document.getElementById(Gridctrlstr+"txt_SONO_id").value == "")
            {
                document.getElementById(Gridctrlstr+"txt_SONO_txtsearch").focus();
            }
        }
        return false;
    }
    else
    {
        if(cbo_Against.value=="2")
        {
            txt_Param=document.getElementById(Gridctrlstr+"txt_Item_webfnparam");
            txt_Customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
            txtSONO=document.getElementById(Gridctrlstr+"txt_SONO_txtsearch")
            txt_Param.value=",'" + txtSONO.value +"',"+ txt_Customerid.value +","+ hid_id.value;
            
        }
        else
        {
            txt_Param=document.getElementById(Gridctrlstr+"txt_Item_webfnparam");
            txt_Customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
            txtSONO=document.getElementById(Gridctrlstr+"txt_SONO_txtsearch")
            txt_Param.value=",'" + txtSONO.value +"',"+ txt_Customerid.value +","+ hid_id.value;
        }   
        return true;
    }
}

        
function fnSerialnoPopup()
{
    
    fngridElements();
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
        HidPartNumber.value="";
        HidSODetailID.value="";
        
        HidSoQty.value=txtQty.value;
        HidSoPack.value=txt_Packing.value;
        HidSoScale.value=txtUOMScale.value;
        HidItemID.value=txt_ItemID.value;
        if(cbo_Against.value=="1")
        {
         HidPartNumber.value=txtPartnumber.value;
        }
        else
        {
         HidPartNumber.value=ddSOItem.value;
        }
        
        
        
        if (trimAll(txtSODetailid.value)=="" || trimAll(txtSODetailid.value)=="0" )
        {
           HidSODetailID.value="0"
        }
        else
        {
//            HidSODetailID.value=ddSOItemid.value;
            HidSODetailID.value=txtSODetailid.value;
        }
        HidSNoType.value=txt_SerialNoType.value;
        HidSerialType.value=txt_SerialNoType.value;
//        alert(HidSODetailID.value);
//        if(hid_RowStatus.value!="1")
//        {
//        window.showModalDialog("../General/SnoFileUploader.aspx?SessNam=DT_SalesDCSerialNoAry","#1","dialogHeight:200px; dialogWidth:300px;"+"edge: Raised; center: Yes;" + "help: No; resizable: Yes; status: No;");
//        }   
        postBackHiddenField(ctrlBasestr+"HidSerialNo");
        
        return true;        
    }

}
        
function fnSeSNoItemValidation()
{
    fngridElements();
    var SaleOrderID="";
    var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
    for(inti=0;inti<=grdSerialNo.rows.length;inti++)
    {
//            txtParam=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_webfnparam");
        
        if((inti + 2) < 10)
            strPrefix = "grdSerialNo_ctl0";
        else
            strPrefix="grdSerialNo_ctl";
        document.getElementById(Gridctrlstr+"txt_SONO_id")
        
        txtParam=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_webfnparam");
        txtParam.value =","+txtItemId.value + "," + txt_SerialNoType.value + "," + cbo_StockPoint.value + "," + chkShowAllBatch.checked + "," + document.getElementById(Gridctrlstr+"txt_SONO_id").value;
        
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
        txtHidQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_HidQuantity");
        txtEHSerialID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtEHSerialID");
        var strQtySplit=UsrCtrlSerialNoID.value;
        
        if(strQtySplit!="")
        {
            var strQty=strQtySplit.split(":");
            
            if(fnIsValidNumber(strQty[1])==true)
            {
            txtEHSerialID.value=strQty[0];
            txtQty.value=strQty[1];
            txtHidQty.value=strQty[1];
            }
        }
         if(parseInt(txtEHSerialID.value)>0)
        {
        //UsrCtrlSerialNo.style.background="white";
        UsrCtrlSerialNo.style.color = "black";
        }
        else
        {
        //UsrCtrlSerialNo.style.background="white";
        UsrCtrlSerialNo.style.color = "red";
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
    fngridElements();
    fnElements();
    txtQty.value=HidAllowedSoQty.value;
}

function fnPacking()
{
    fngridElements();
    if(trimAll(txt_Packing.value)=="0")
        txt_Packing.value="";

    if(trimAll(txt_Packing.value)!="")
        txt_Packing.value=parseInt(txt_Packing.value);
}
    
function fnSnoAddClear()
{
    lblQtyErrMsg=document.getElementById(pageCtrlBaseStr+"lblQtyErrMsg");        
    lblQtyErrMsg.value ="";
    
    fngridElements();
    var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
    
    pnlSerialNo=document.getElementById(pageCtrlBaseStr+"pnlSerialNo");
    pnlSerialNo.style.display="none";
    postBackHiddenField(ctrlBasestr+"HidSNoSessionClear");
}
    
function fnSnoAdd()
{
    fngridElements();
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
            txt_SnoHidQuantity=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_HidQuantity");
            UsrCtrlSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_txtsearch");
            UsrCtrlSerialNoID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_id");
            
    //        if(trimAll(txtSerialNo.value)=="")
    //                strerrmsg="SerialNo should not be Empty \n";
            
            if((trimAll(UsrCtrlSerialNoID.value)=="") || (trimAll(UsrCtrlSerialNoID.value)=="0"))
                strerrmsg="Valid SerialNo (or) SerialNo should not be Empty \n";
                    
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
function fnPartnoSelect(flagIndex)
 {
    fngridElements();
    fnElements();
    if (flagIndex == 0) 
    {
         strParam =fnconcat("itemcode" , OleDbTypeVarChar  ,hidOLDPartNumber.value,1);
         strParam +=fnconcat("Date" , OleDbTypeDBDate  ,txt_Date.value,1);
         strParam += fnconcat("CustomerID", OleDbTypeInteger, txt_CustomerID.value, 1);
         fnCallWS("SalseDeliveryService", strParam, "fn_GetItemData", "fn_RetItemDet")
    }
    else if (flagIndex == 1) 
    {
        txtPartnumberid.value = hidNewItemID.value;
        txtPartnumber.value = hidNewPartNumber.value;
        fnCallWS("SearchList", hidNewItemID.value, "fnGetPartno", fndirectresultNew)
//        strParam =fnconcat("itemcode" , OleDbTypeVarChar  ,hidNewPartNumber.value,1);
//        strParam +=fnconcat("Date" , OleDbTypeDBDate  ,txt_Date.value,1);
//        strParam +=fnconcat("CustomerID" , OleDbTypeInteger  ,txt_CustomerID.value,1);
    }
    
    pnlPartNumber.style.display = "none";
    hidNewItemID.value = "";
    hidNewPartNumber.value = "";
    hidOLDItemID.value = "";
    hidOLDPartNumber.value = "";
}
// -- New Part Number Related Ctrl -- //

function fndirectresultNew(result) {

    fngridElements();
    lblItemStock.innerText = "";
    var stritemdet = result;
    var stritems = stritemdet.split("^");
    if (stritems.length != 0) {
        txtPartnumber.value = stritems[1];
        txtPartnumberid.value = stritems[0];
        fnSelectItem(3);
    }
}
