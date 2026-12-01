    var masterctrl="IdeatecTransaction";
    var contentholder="ContentPlaceHolder1";
    var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
    var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
    var ctrlhstr =masterctrl+"_" + contentholder +"_"+"THIRDLEVEL"+"_"+"HiddenSecondLevel";
    var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
        
    var txtPartnumber;
    var txtPartnumberID;
    var txtItem;
    var txtItemId;
    var txt_Itemid;
    var txtRate;
    var txtQty;
    var txtAmount;
    var txtuomid;
    var lblMsg;
    var gv_ID;
    var txtQtyReceive;
    var txtCurrentQty;
    var Hid_PopUp;
    var txt_Date;
    var txt_UomScale;
    var txt_CR;
    
    var txt_Uom;
    var txt_UomId;
    var txt_BaseUomScale;
    var txtBaseRate;     
    var txtBaseQty;
    var txtBaseuom;
    var txtBaseuomid;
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
    var txt_PartNumber;
    var txt_Service;
    // -- New Part Number Related Ctrl -- // 
    
    var txt_Dic;
    var txt_DicAmount;  
    var txt_ItemRate; 		        
function fnOpenPopUp()
{
    var strerrmsg="";
    if(fnRestrictSplChars()==false)
        return false;
        
    fnElements();
    fnGetGridElements();
    
    if(trimAll(txt_SupplierID.value)=="") 
        strerrmsg+="Supplier Name \n"; 
        
    if(trimAll(txt_Date.value)=="") 
        strerrmsg+="Date \n";
    
    
     if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        document.getElementById(pageCtrlBaseStr+"usrctrlsupplier_txtsearch").focus();
        return false;
    }
    if(trimAll(txtItemId.value)=="")
        window.open("../Search/GN_POItemSearch.aspx?DtNm=SessPO&DetailFieldNm=PODetailId&chkRQ=1&ModIndex=1&Dt=" + txt_Date.value + "&GUID=" + hidSessionId.value);
    else
       window.open("../Masters/Item.aspx?id="+txtItemId.value+"&popup=1");

          
       //txtItem
       
    return true;
}
        
           
function fnGetGridElements()
{
   // 

    txtPartnumber=document.getElementById(Gridctrlstr+"txt_PartNumber_txtsearch");
    txtPartnumberID=document.getElementById(Gridctrlstr+"txt_PartNumber_id");
    txt_PartNumber=document.getElementById(Gridctrlstr+"txt_PartNumber");
    txtItem=document.getElementById(Gridctrlstr+"txt_Item_txtsearch");
    txtItemId=document.getElementById(Gridctrlstr+"txt_Item_id");
    txt_Itemid = document.getElementById(Gridctrlstr + "txt_Itemid");
    txtRate=document.getElementById(Gridctrlstr+"txt_Rate");
    txtQty=document.getElementById(Gridctrlstr+"txt_Qty");
    txtuomid=document.getElementById(Gridctrlstr+"txt_uomid");
    txtAmount=document.getElementById(Gridctrlstr+"txt_Amount");
    txtQtyReceive=document.getElementById(Gridctrlstr+"txt_QtyReceive");
    txtCurrentQty=document.getElementById(Gridctrlstr+"txt_CurrentQty");
    txt_CR=document.getElementById(Gridctrlstr+"txt_CR");
    gv_ID=document.getElementById(ctrlstr+"GV_IdeaGrid");
    txt_UomScale = document.getElementById(Gridctrlstr + "txt_UomScale");
    
    txt_Uom=document.getElementById(Gridctrlstr+"DDL_uom_txtsearch");
    txt_UomId=document.getElementById(Gridctrlstr+"DDL_uom_id");
    txt_BaseUomScale=document.getElementById(Gridctrlstr+"txt_BaseUomScale");
    txtBaseRate=document.getElementById(Gridctrlstr+"txt_BaseRate");
    txtBaseQty=document.getElementById(Gridctrlstr+"txt_BaseQty");
    txtBaseuom=document.getElementById(Gridctrlstr+"txt_Baseuom");
    txtBaseuomid=document.getElementById(Gridctrlstr+"txt_Baseuomid");
    txt_Description = document.getElementById(Gridctrlstr + "txt_Description"); 
    
    DDL_IsVat=document.getElementById(Gridctrlstr+"DDL_IsVat_txtsearch");
    DDL_IsVat_id=document.getElementById(Gridctrlstr+"DDL_IsVat_id");
    txtTaxID=document.getElementById(Gridctrlstr+"txt_TaxID");
    chk_Vat=document.getElementById(pageCtrlBaseStr+"chkVat");
    
    txt_Service=document.getElementById(Gridctrlstr+"txt_Service");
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
    txt_Dic = document.getElementById(Gridctrlstr + "txt_Dic");
    txt_DicAmount = document.getElementById(Gridctrlstr + "txt_DicAmount");
    txt_ItemRate =document.getElementById (Gridctrlstr +"txt_ItemRate");
    
}

function fnGridValidate()
{

    var strerrmsg="";
    fnGetGridElements();
    fnElements();
    fnGridBtnCtrl(false, pageCtrlStr);
    
    if(trimAll(txtItem.value)=="") 
        strerrmsg+="Item\n";
        
    if(trimAll(txtPartnumberID.value)=="") 
        strerrmsg+="Part Number\n";
        
    if(txt_UomId.value=="") 
        strerrmsg+="UOM\n";
        
    fnreplacezero(txtQty);
    if(fnIsValidNumber(txtQty.value)==false)
        txtQty.value="";
    
    fnreplacezero(txtRate);
    if(fnIsValidNumber(txtRate.value)==false)
        txtRate.value="";
            
    if(fnIsValidNumber(txtRate.value)==false)
        txtRate.value="";
    
    if(trimAll(txtRate.value)=="") 
        strerrmsg+="Rate\n";
        
        
        if(fnIsValidNumber(txt_ItemRate.value)==false)
        txt_ItemRate.value="";
            
    if(fnIsValidNumber(txt_ItemRate.value)==false)
        txt_ItemRate.value="";
    
    if(trimAll(txt_ItemRate.value)=="") 
        strerrmsg+="Item Rate\n";
        
        
    if(trimAll(txtRate.value)!="")    
    if(trimAll(txtRate.value)=="0") 
       strerrmsg+="Rate Should be Greater than Zero\n"; 
        
    if(fnIsValidNumber(txtQty.value)==false)
        txtQty.value="";
        
    if(trimAll(txtQty.value)=="") 
        strerrmsg+="Qty\n";

    if(trimAll(txtQty.value)!="") 
        if(trimAll(txtQty.value)=="0")    
            strerrmsg+="Qty Should be greater than zero\n";    
     
     if(trimAll(hidMultiUomController.value)=="1")
        if(trimAll(txtBaseRate.value)=="" || parseFloat(txtBaseRate.value)==0) 
            strerrmsg+="Base Rate\n";      
                    
    if(trimAll(hidMultiUomController.value)=="1")
        if(txtBaseuom.value=="") 
            strerrmsg+="Base UOM\n"; 
              
            if(trimAll(txt_Dic.value) =="")
            txt_Dic.value="0"; 
            
            if(trimAll(txt_DicAmount.value)=="")
            txt_DicAmount.value="0";  
                 
    
    if(trimAll(hidMultiUomController.value)=="1")
        if(trimAll(txtBaseQty.value)=="" || parseFloat(txtBaseQty.value)==0) 
            strerrmsg+="Base Qty\n";
    if (parseFloat (txt_Dic.value)>parseFloat(99.99))
    {
    strerrmsg+="Discount % Should beeee Less than 99.99\n";
    }
            
    if(chk_Vat.checked==true||chk_GST.checked==true)
    {
        if (DDL_IsVat_id.value=="")
            strerrmsg+="Tax \n";
        else if(DDL_IsVat.value=="")    
            strerrmsg+="Tax \n"; 
    }     
               
    var lblMsg=document.getElementById("lblmsg");
         lblMsg.innerText="";
        
    if(strerrmsg!="")
    {
        fnreplacezero(txtRate);
        fnreplacezero(txtQty);
        fnreplacezero(txtBaseRate);
        fnreplacezero(txtBaseQty);
        fnreplacezero(txtAmount);
        alert("Enter Valid Data for.\n" +strerrmsg);    
        fnGridBtnCtrl(true, pageCtrlStr);  
        return false;
    }
    
    else
    {
        fnreplacezero(txtRate);
        fnreplacezero(txtBaseRate);
        fnreplacezero(txtAmount);
        fnreplacezero(txtQty);
        fnreplacezero(txtBaseQty);
        
        if(fnIsValidNumber(txtQty.value)==false)
            txtQty.value="";
    
        if(fnIsValidNumber(txtRate.value)==false)
            txtRate.value="";
            
        if(fnIsValidNumber(txtBaseQty.value)==false)
            txtBaseQty.value="";
    
        if(fnIsValidNumber(txtBaseRate.value)==false)
            txtBaseRate.value="";    
    
        if(fnIsValidNumber(txtAmount.value)==false)
            txtAmount.value="";
            
            txtRate.value=custRound(txtRate.value,RatePrecision);
            txtQty.value=custRound(txtQty.value,txt_UomScale.value);
            txtBaseRate.value=custRound(txtBaseRate.value,RatePrecision);
            txtBaseQty.value=custRound(txtBaseQty.value,txt_BaseUomScale.value);
            //txtAmount.value = parseFloat(txtRate.value) * parseFloat(txtQty.value);
           // if (txt_Dic.value >0)
          //  {
           // var strDiscount = ((parseFloat(txt_ItemRate.value)* parseFloat (txtQty.value))*(parseFloat(txt_Dic.value)/parseFloat(100))) 
           // txt_DicAmount.value =  strDiscount; 
           // txt_DicAmount.value=custRound(txt_DicAmount.value,RatePrecision);
           // txtAmount.value = (parseFloat(txt_ItemRate.value)*parseFloat (txtQty.value))- txt_DicAmount.value;
           // txt_DicAmount.value=custRound(txt_DicAmount.value,RatePrecision)
            if(txt_UomId.value!=txtBaseuomid.value)
             {
           txtBaseRate.value=txtAmount.value/txtBaseQty.value;
           txtBaseQty.value=custRound(txtBaseQty.value,txt_BaseUomScale.value);
           txtBaseRate.value=custRound(txtBaseRate.value,RatePrecision);
           //txtRate.value=txtAmount.value/txtQty.value;
           //txtRate.value=custRound(txtRate.value,RatePrecision);
            }
            else
            {
            txtBaseQty.value=custRound(txtBaseQty.value,txt_BaseUomScale.value);
            txtBaseRate.value=custRound(txtBaseRate.value,RatePrecision);
             }
            // } 
           // else
           // {
          // // txt_Dic.value=0;
           // txt_DicAmount.value=0;
           // txtRate.value=custRound(txt_ItemRate.value,RatePrecision);
            //txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
            //}
            //txtAmount.value=custRound(txtAmount.value,RatePrecision);
        return true;
    }
}
            
function fnBlur( )
{ 
    GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
    if(GridBtnAdd!=null)
        GridBtnAdd.focus();
    GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
    if(GridBtnUpdate!=null)
        GridBtnUpdate.focus();
}
            
function fnChange(flag)
{
    //
    var strerrmsg="";
    fnGetGridElements();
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
    //     
              if ((txt_Dic.value > 0) && (txt_ItemRate.value > 0) &&(txtQty.value > 0)&&(txt_Dic.value !="") ==true)
             {
                 if(parseFloat(txt_Dic.value) > parseFloat(99.99))
                  {
                    strerrmsg="Discount % Should be less than 99.99"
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
                 txtAmount.value=custRound(txtAmount.value,RatePrecision);
                if (strerrmsg > "")
                {
                alert(strerrmsg);
                }
   
}
    
}
        
function fnSelectItem(selIndex)
{

    var strerrmsg="";

    fnGetGridElements();
    fnElements();
    if(selIndex=="1")
    {
        if(trimAll(txt_Date.value)=="")
            strerrmsg+="Date \n"; 
            
        if(trimAll(txt_SupplierID.value)=="") 
            strerrmsg+="Supplier Name\n"; 
            
        if(trimAll(txtPartnumber.value)=="") 
            strerrmsg+="Part Number\n";
        
        if(strerrmsg!="")
        {
            alert("Enter Valid Data for.\n" +strerrmsg);
            txtPartnumber.value="";
            return false;
        }
        // -- New Part Number Related Ctrl -- //    
                
        var Itemcode = new Array();
        var strtxt=txtPartnumber.value;
        Itemcode = strtxt.split(",");
        if (Itemcode.length > 1) {
            txtPartnumber.value = Itemcode[0];
            if (Itemcode[2] == txtPartnumberID.value) {
                var strParam = "";
                strParam = fnconcat("itemCode", OleDbTypeVarChar, Itemcode[0], 1);
                strParam += fnconcat("CurDate", OleDbTypeDBDate, txt_Date.value, 1);
                fnCallWS("PurchaseOrderService", strParam, "GetItemData", fndirectresult)
            }
            else {
                pnlPartNumber.style.display = "table-cell";
                lblItems.innerText = "Selected Part No '" + Itemcode[0] + "' is now available as New Part No '" + Itemcode[3] + "' \nIf you want to switch to New Part No'" + Itemcode[3] + "' \nPress OK"

                hidNewItemID.value = Itemcode[2];
                hidNewPartNumber.value = Itemcode[3];
                hidOLDItemID.value = txtPartnumberID.value;
                hidOLDPartNumber.value = Itemcode[0];
                if (hidStockFlag.value == "1") {
                    btnCancel.style.display = "none";
                    btnOk.style.display = "none";
                    strParam = txtPartnumberID.value + ',' + Itemcode[2];
                    SearchList.fn_GetItemStock(strParam, fnReturnItemStock);
                }
            }
        }
        // -- New Part Number Related Ctrl -- //                               
       
    }
    
    if(selIndex=="2")
    {
    
        if(trimAll(txt_UomId.value)=="")
        {  
            alert("Enter UOM");
            return false;
        }
        else 
        {
            var ItemUom = new Array();
            var strtxt=txt_Uom.value;
            ItemUom = strtxt.split(",");
            if (ItemUom.length > 1) {
                document.getElementById(Gridctrlstr + "DDL_uom_txtsearch").value = ItemUom[0];
                document.getElementById(Gridctrlstr + "DDL_uom_id").value = txt_UomId.value;
                document.getElementById(Gridctrlstr + "txt_uomid").value = txt_UomId.value;
                document.getElementById(Gridctrlstr + "txt_UomScale").value = ItemUom[1];
            }
        }
        if(txtuomid.value != txtBaseuomid.value)
        {
            txtBaseQty.disabled=false;
            txtBaseQty.value="0";
            txtBaseRate.value="0";
        }
        else
        {
            txtBaseQty.disabled=true;
            txtBaseQty.value=custRound(txtQty.value,txt_BaseUomScale.value);
            txtQty.value=custRound(txtQty.value,txt_UomScale.value);
            txtBaseRate.value=custRound(txtRate.value,RatePrecision);
        }
      
    }

    if(selIndex==3)
    {
        if(trimAll(txt_Date.value)=="")
            strerrmsg+="Date \n"; 
            
        if(trimAll(txt_SupplierID.value)=="") 
            strerrmsg+="Supplier Name\n"; 
            
       
        if(strerrmsg!="")
        {
            alert("Enter Valid Data for.\n" +strerrmsg);
            txtPartnumber.value="";
            return false;
        }
        
        var Itemcode = new Array();
        var strtxt=txtItem.value;
        Itemcode = strtxt.split(",");
        if (Itemcode.length > 1) {
            txtItem.value = Itemcode[0];
            txtPartnumber.value = Itemcode[1];
            txtPartnumberID.value = txtItemId.value;
            var strParam = "";
            strParam = fnconcat("itemCode", OleDbTypeVarChar, Itemcode[1], 1);
            strParam += fnconcat("CurDate", OleDbTypeDBDate, txt_Date.value, 1);
            fnCallWS("PurchaseOrderService", strParam, "GetItemData", fndirectresult)
        }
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
    
}
      
function fndirectresult(result)
{   
 
    fnGetGridElements();
    var stritemdet = result;
    var stritems = stritemdet.split("^");
    var rateover = document.getElementById(pageCtrlBaseStr+"hidreateoverride"); 
    
    if (stritems.length !=0)
    {
        if(rateover.value=="0")
        {       
            //txtRate.disabled=true;
            //txtRate.className="txtbox_bold";
            txt_ItemRate.disabled=false;
            txt_ItemRate.className="txtbox_bold";
        }
        fnTruncateDecimal(txtRate);
        txtItem.value = stritems[0];
        if (txtItemId !=null)
            txtItemId.value = stritems[1];
        if (txt_Itemid!=null)
        txt_Itemid.value = stritems[1];
        //txtRate.value=stritems[2];
        txt_ItemRate.value=custRound(stritems[2],RatePrecision);
        txtRate.value=custRound(stritems[2],RatePrecision);
        
    //                        txtuom.value = stritems[3];
        txt_Uom.value = stritems[3];
        txt_UomId.value = stritems[4];
        txtuomid.value = stritems[4];
        txt_UomScale.value = stritems[5];
        txt_CR.value=stritems[6];
        txtBaseuomid.value = stritems[7];
        txt_BaseUomScale.value = stritems[8];
        txtBaseuom.value = stritems[9];
        
        DDL_IsVat.value=stritems[10];
        txtTaxID.value = stritems[11];
        DDL_IsVat_id.value= stritems[11];
        
        txt_Service.value = stritems[12];
        txt_Description.value=stritems[13];
        
        fnTruncateDecimal(txtRate);
        fnreplacezero(txtRate);
            
        if(stritems[4]==stritems[7])
        {
            txtBaseRate.value=custRound(stritems[2],RatePrecision);
            txtBaseQty.disabled=true;
        }
        else
        {
            txtBaseQty.disabled=false;
            txtBaseQty.value="0";
            txtBaseRate.value="0";
        }
        
        if(stritems[12] == 1)
        {
         //txtQty.value = 1;
         txtBaseQty.value=txtQty.value;
         //txtQty.disabled=true;
         if(txt_ItemRate.value > 0)
         txtAmount.value =parseFloat(txtQty.value) * parseFloat(txt_ItemRate.value);
        }
        else
        {
        txt_ItemRate.disabled=false;
       // txtQty.disabled=false;
        }
                      
//            if(trimAll(hidMultiUomController.value)=="0")
//              { 
//                  txtBaseQty.disabled=false;
//                  txt_Uom.disabled=true;
//              }
//              else
//                  {
//                      txtBaseQty.disabled=true;
//                      txt_Uom.disabled=false;
//                  }  
    }
    ctrlColor();
}
            
function ctrlColor()
{
    fnGetGridElements();
    var rateover = document.getElementById(pageCtrlBaseStr+"hidreateoverride"); 
    if(txt_CR.value=="1" )
    {
     //   txtRate.className=ItemRateCtrl;
        if(rateover.value=="1")
            {
//            txtRate.disabled=false;
//            txtRate.className=ItemRateCtrl;
             txt_ItemRate.disabled=false;
            txt_ItemRate.className=ItemRateCtrl;
            }
        else
           {
            //txtRate.disabled=true;
            txt_ItemRate.disabled=true;
          //  txtRate.className=ItemRate;
            }
    }
    if(txt_CR.value=="3")
    {
        //txt_Rate.className=ChangedRateCtrl;
        txt_ItemRate.className=ChangedRateCtrl;
        if(rateover.value=="1")
           // txtRate.disabled=false;
            txt_ItemRate.disabled=false;
        else
            //txtRate.disabled=true;
             txt_ItemRate.disabled=true;
    }
    if(txt_CR.value=="2")
    {
        
        if(rateover.value=="1")
        {
//         txtRate.disabled=false;
//         txtRate.className="txtbox"; 
         txt_ItemRate.disabled=false;  
          txt_ItemRate.className="txtbox"; 
        }
        else
        {
//            txtRate.className="txtbox_bold";
//            txtRate.disabled=true;
            txt_ItemRate.className="txtbox_bold";
            txtRate.disabled=true;
        }
//       txtRate.className=WithOutItemRateCtrl;
txt_ItemRate.className=WithOutItemRateCtrl;
    }
}

function fncolorgrid()
{
 //
    fnGetGridElements();
    gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
    if (gv_ID!= null)
    {
        for(i=0;i<gv_ID.rows.length;i++)
        {            

            if (gv_ID.rows[i].cells[22].innerText == "1")
                gv_ID.rows[i].cells[7].className=ItemRate;

            if (gv_ID.rows[i].cells[22].innerText == "2")
                gv_ID.rows[i].cells[7].className=WithOutItemRate;

            if (gv_ID.rows[i].cells[22].innerText == "3")
                gv_ID.rows[i].cells[7].className=ChangedRate ;
        }
        ctrlColor();
        txtRate.style.cssClass="grid_color";
    }
}
            
//            function fnRetItems(result)
//            {
//                if(result!="-1" && result!="-100")
//                {
//                    fnGetGridElements();
//                    var arRet = result.split("#");
//                    txtItem.value=arRet[0];
//                    txtItemId.value=arRet[1];
//                    txtRate.value=arRet[2];
//                    txtQty.value=0;
//                    txtuom.value=arRet[3];
//                    txtuomid.value=arRet[4];
//                    txt_UomScale.value=arRet[5];
//                    var hfocus=document.getElementById(pageCtrlStr+"hidfocus");
//                    hfocus.value="5";
//                }
//                fnFocus(2);
//            }
            
function fnclearCtrl()
{
    fnGetGridElements();
    txtPartnumber.value="";
    txtPartnumberID.value="0";
    txtItem.value="";
    txtItemId.value="0";
    txt_Itemid.value="0";
    txtRate.value="";
    txtQty.value="";
    txtuomid.value="0";
    txtAmount.value="";
    txt_UomScale.value="0";
    txt_CR.value="0";
    txt_Uom.value =" ";
    txt_UomId.value ="0";
    txt_BaseUomScale.value ="0";
    txtBaseRate.value="0";
    txtBaseuom.value ="";
    txtBaseuomid.value ="0";
    txtBaseQty.value="";        

}

function fnvalidatepartnumber(vFlag)
{
    var strerrmsg="";
    fnElements();
    fnGetGridElements();
    
    if(vFlag==1)
    {
        if(trimAll(txt_Date.value)=="")
            strerrmsg+="Date \n"; 
            
        if(trimAll(txt_SupplierID.value)=="") 
            strerrmsg+="Supplier Name\n";
     
        if(strerrmsg!="")
        {
            document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").focus();
            alert("Enter Valid Data for.\n" +strerrmsg);
            txtPartnumber.value="";
            txt_Supplier.value="";
            return false;
        }
    }       
    
    if(vFlag==2)
    {
        if(trimAll(txt_Date.value)=="")
            strerrmsg+="Date \n"; 
            
        if(trimAll(txt_SupplierID.value)=="") 
            strerrmsg+="Supplier Name\n";
            
        if(trimAll(txtPartnumber.value)=="") 
            strerrmsg+="Part Number\n";

        if(trimAll(txtPartnumber.value)!="")    
            if(trimAll(txtPartnumberID.value)=="")
            strerrmsg+="Part Number\n";  
        
        
        if(strerrmsg!="")
        {
            alert("Enter Valid Data for.\n" +strerrmsg);
            if(trimAll(txt_SupplierID.value)=="")
            {
              document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").focus();
              txt_Supplier.value="";
            } 
            else
            { 
              document.getElementById(Gridctrlstr+"txt_PartNumber_txtsearch").focus();
              //txtPartnumber.value="";
            }
            return false;
        }
        else
        {
            txt_Param=document.getElementById(Gridctrlstr+"DDL_uom_webfnparam");
            txt_Param.value=",'" + txtPartnumberID.value + "'"
//            txt_Param.value=",'" + txtPartnumberID.value + "'"
            return true;
        }
    }
}


function fnVatChange()
{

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
 
    fnGetGridElements();
    fnElements();
    if (flagIndex == 0) 
    {
        strParam =fnconcat("itemCode" , OleDbTypeVarChar  ,hidOLDPartNumber.value,1);
        strParam += fnconcat("CurDate", OleDbTypeDBDate, txt_Date.value, 1);
        fnCallWS("PurchaseOrderService", strParam, "GetItemData", fndirectresult)
    }
    else if (flagIndex == 1) 
    {
        txtPartnumberID.value = hidNewItemID.value;
        txtPartnumber.value = hidNewPartNumber.value;
        fnCallWS("SearchList", hidNewItemID.value, "fnGetPartno", fndirectresultNew)
//        strParam =fnconcat("itemCode" , OleDbTypeVarChar  ,hidNewPartNumber.value,1);
//        strParam +=fnconcat("CurDate" , OleDbTypeDBDate  ,txt_Date.value,1);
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
        txtPartnumberID.value = stritems[0];
        fnSelectItem(1);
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
