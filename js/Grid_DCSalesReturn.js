// JScript File
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_" ;
  var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
  var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     
  
  var txt_BillNo;
  var txt_BillNoID;
  var txt_PartNumber;
  var txt_PartNumberID;
  var txt_DCSID;
  var txt_DCSItem_DetailId_Id;
  var ddDCSaleItemDetailId;
  var txt_Item;
  var txtItemId;
  var txtRate;
  var txtQty;
  var txtuom;
  var txtuomid;
  var txtAmount;
  var txtDCSaleNo;
  var txtDCSaleID;
  var lblMsg;
  var SelItem; 
  var txt_ChangeIndex;
  var btnitem;
  var txtUOMScale;
  var txt_CR;
  var btn_NoItem;
  var txt_SORef;

  var txt_Packing;
  var txt_SerialNoType;
  var HidSerialType;
  var HidPackCount;
  var HidSerialFlag;
  var HidInvPack;
  var HidInvQty;
  var HidItemID;
  var HidSIDetailID;
  var HidSNoSessionAdd;
  var HidAllowedInvQty;
  var hid_RowEdit;
  var grdSerialNo;
  var btn_SerialNo;
  var txt_SerialNoName;
  var HidPartNumber;
  var txt_ItemID;
  
  
function fnGeneral()
{

}
 function fnGetGridElements()
         {
  
            txt_BillNo=document.getElementById(Gridctrlstr+"txt_BillNo_txtsearch");
            txt_BillNoID=document.getElementById(Gridctrlstr+"txt_BillNo_id");
            txt_PartNumber=document.getElementById(Gridctrlstr+"txt_PartNumber_txtsearch");
            txt_PartNumberID=document.getElementById(Gridctrlstr+"txt_PartNumber_id");
            txt_DCSID=document.getElementById(Gridctrlstr+"txt_DCSID");
            txt_DCSItem_DetailId_Id = document.getElementById(Gridctrlstr +"txt_DCSItem_DetailId_Id");
            txtDCSaleNo=document.getElementById(Gridctrlstr+"txt_DCSNO");
            txtDCSaleID=document.getElementById(Gridctrlstr+"txt_DCSID");
            ddDCSaleItemDetailId = document.getElementById(Gridctrlstr +"txt_DCSItem_DetailId_Id");
            txtPartnumber=document.getElementById(Gridctrlstr+"txt_Partnumber");
            txt_Item=document.getElementById(Gridctrlstr+"txt_Item_txtsearch");
            txtItemId=document.getElementById(Gridctrlstr+"txt_Itemid");
            txt_ItemID=document.getElementById(Gridctrlstr+"txt_Item_id");
            txtRate=document.getElementById(Gridctrlstr+"txt_Rate");
            txtQty=document.getElementById(Gridctrlstr+"txt_Qty");
            txtuom=document.getElementById(Gridctrlstr+"txt_uom");
            txtuomid=document.getElementById(Gridctrlstr+"txt_uomid");
            txtUOMScale=document.getElementById(Gridctrlstr+"txt_UOMScale");
            txtAmount=document.getElementById(Gridctrlstr+"txt_Amount");
            txt_CR=document.getElementById(Gridctrlstr+"txt_CR");
            btnitem=document.getElementById(Gridctrlstr+"btn_InvNo");
            txt_ChangeIndex=document.getElementById(ctrlSecondstr+"txtChangeIndex");
            btn_NoItem=document.getElementById(Gridctrlstr+"btn_NoItem");
            txt_SORef=document.getElementById(Gridctrlstr+"txt_SORef");
            
            txt_Packing=document.getElementById(Gridctrlstr+"txt_Packing");     
            txt_SerialNoType=document.getElementById(Gridctrlstr+"txt_SerialNoType");
            HidSerialType=document.getElementById(ctrlBasestr+"HidSerialType");
            HidPackCount=document.getElementById(ctrlBasestr+"HidPackCount");
            HidSerialFlag=document.getElementById(ctrlBasestr+"HidSerialFlag");
            HidInvPack=document.getElementById(ctrlBasestr+"HidInvPack");
            HidInvQty=document.getElementById(ctrlBasestr+"HidInvQty");
            HidItemID=document.getElementById(ctrlBasestr+"HidItemID");
            HidPartNumber=document.getElementById(ctrlBasestr+"HidPartNumber");
            HidSIDetailID=document.getElementById(ctrlBasestr+"HidSIDetailID");
            HidSNoSessionAdd=document.getElementById(ctrlBasestr+"HidSNoSessionAdd"); 
            HidAllowedInvQty=document.getElementById(ctrlBasestr+"HidAllowedInvQty");
            hid_RowEdit=document.getElementById(ctrlBasestr+"hid_RowEdit");
            grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
            btn_SerialNo=document.getElementById(Gridctrlstr+"btn_SerialNo");
            hidShowAllItems=document.getElementById(ctrlBasestr+"hidShowAllItems");
            chkShowAllBatch=document.getElementById(ctrlBasestr+"chkShowAllBatch");
            txt_SerialNoName = document.getElementById(Gridctrlstr + "txt_SerialNoName");
            btn_SerialNo = document.getElementById(Gridctrlstr + "btn_SerialNo");
  }
          
 
         function fnGridValidate()
            {
             
               var strerrmsg="";
               fnGetGridElements();
               fnGridBtnCtrl(false, ctrlstr);
               var txtSerialNoQty="0.00";
               var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
    
                     if(fnRestrictSplChars()==false)
                        return false;
                                    
                    if(trimAll(txt_BillNoID.value)=="") 
                        strerrmsg+="BillNo\n";
                        
                    if(trimAll(txt_PartNumberID.value)=="") 
                        strerrmsg+="Part Number\n";
                        
//                    if(trimAll(txtItemId.value)=="") 
//                        strerrmsg+="Item \n";
                    if(trimAll(txt_ItemID.value)=="") 
                        strerrmsg+="Item \n";
                        
                    fnreplacezero(txtRate);
                    if(fnIsValidNumber(txtRate.value)==false)
                        txtRate.value="";
                        
                     if(trimAll(txtRate.value)=="") 
                        strerrmsg+="Rate \n";
                        
                     fnreplacezero(txtQty);
                     if(fnIsValidNumber(txtQty.value)==false)
                        txtQty.value="";
                        
                     if(trimAll(txtQty.value)=="") 
                        strerrmsg+="Qty \n";  
                     
//                     if((txt_Packing.value=="") && (txt_SerialNoType.value!="0"))
//                        strerrmsg+="pkg\n";                      
                                             
                     fnreplacezero(txtAmount);
                     if(fnIsValidNumber(txtAmount.value)==false)
                        txtAmount.value="";
                        
                     if(txt_SerialNoType.value!="0")
                        if(trimAll(HidSerialFlag.value)!="1")
                            strerrmsg+="Serial Number details\n"; 
                            
            if ((grdSerialNo!= null) && (txt_SerialNoType.value!="0"))
            {
                if (parseFloat(txtQty.value) != parseFloat(HidAllowedInvQty.value))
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
                    txtSerialNoQty=parseFloat(txtSerialNoQty)+ parseFloat(txt_SnoQty.value);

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
            
              if(trimAll(txt_SerialNoType.value)!="0")
                {
                    if (parseFloat(txtQty.value) != parseFloat(HidAllowedInvQty.value))
                       strerrmsg+="Qty must be match with SerialNo Qty\n";
                
//                    if(trimAll(txt_SerialNoType.value)=="2")
//                    { 
                        if(parseFloat(txt_Packing.value)!=parseFloat(HidInvPack.value))
                            strerrmsg+="Pkg must be match with SerialNo Pkg\n"; 
//                    }
                }
            
                     if(trimAll(txtAmount.value)=="") 
                       strerrmsg+="Amount\n";
                       
                if(trimAll(txt_Packing.value)=="")
                    txt_Packing.value=0;
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            fnGridBtnCtrl(true, ctrlstr);
                            return false;
                        }
                    else{
                        HidSerialFlag.value="";
                        hid_RowEdit.value = "0";
                        fnTruncateDecimal(txtAmount);
                        fnTruncateDecimal(txtRate);
                        fnTruncateDecimal(txtQty);
                        txtQty.value=custRound(txtQty.value,txtUOMScale.value);
                        txtRate.value=custRound(txtRate.value,RatePrecision);
                        txtAmount.value=custRound(txtAmount.value,RatePrecision);
                        if(fnIsValidNumber(txtRate.value)==false)
                            txtRate.value="";
                        if(fnIsValidNumber(txtQty.value)==false)
                            txtQty.value="";
                        if(fnIsValidNumber(txtAmount.value)==false)
                            txtAmount.value="";
                        HidAllowedInvQty.value = "";                        
                        return true;
                      }
            }
        
        
        function fnChange(flag)
        {
            var strerrmsg="";
            fnGetGridElements();
           if(flag=="1")
              {
              fnreplacezero(txtRate);
              if(fnIsValidNumber(txtRate.value)==false)
                        txtRate.value="";
                        
//              if(trimAll(txtRate.value)=="") 
//                       txtRate.value="0";
              
              fnreplacezero(txtQty);
              if(fnIsValidNumber(txtQty.value)==false)
                        txtQty.value="";
                        
//              if(trimAll(txtQty.value)=="") 
//                      txtQty.value="0";
                      
              txt_CR.value="4";
              txtRate.value=custRound(txtRate.value,RatePrecision);
              txtQty.value=custRound(txtQty.value,txtUOMScale.value);
              txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
              txtAmount.value=custRound(txtAmount.value,RatePrecision);
              fnreplacezero(txtQty);
              fnreplacezero(txtRate);
              fnreplacezero(txtAmount);
              if(fnIsValidNumber(txtAmount.value)==false)
                        txtAmount.value="";
                        
               ctrlColor();       
               }
               else
               {     
                  fnreplacezero(txtRate);
                  if(fnIsValidNumber(txtRate.value)==false)
                        txtRate.value="";
                        
                  fnreplacezero(txtQty);
                  if(fnIsValidNumber(txtQty.value)==false)
                            txtQty.value="";
                            
                          
                  txtRate.value=custRound(txtRate.value,RatePrecision);
                  txtQty.value=custRound(txtQty.value,txtUOMScale.value);
                  txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
                  txtAmount.value=custRound(txtAmount.value,RatePrecision);
                  
                  fnreplacezero(txtQty);
                  fnreplacezero(txtRate);
                  fnreplacezero(txtAmount);
                  if(fnIsValidNumber(txtAmount.value)==false)
                            txtAmount.value="";
                }
                        
        }
        
            
               
                 
                 function fnSelectItem(selIndex)
                 {
                     
                       fnGetGridElements();
                       txt_ChangeIndex.value=selIndex;
                       hid_RowEdit.value = "0";
                       
                       if(selIndex==1)
                       {
                       if(trimAll(txt_BillNo.value)=="")
                        {  
                            alert("Enter BillNo");
                            return false;
                        }
                        else
                        {
// Nathan                        
//                        var Itemcode = new Array();
//                        var strtxt=txt_BillNo.value;
//                        Itemcode = strtxt.split("/");
//                        txt_BillNo.value = Itemcode[0];
                        txt_DCSID.value=txt_BillNoID.value;
// Nathan                        
                        }             
                                                          
                       }
                       if(selIndex==2)
                       {
                           if (trimAll(txt_PartNumber.value) == "") {
                               alert("Enter PartNumber");
                               return false;
                           }
                           else {
                               var PartNO = new Array();
                               var strPNOtxt = txt_PartNumber.value;
                               PartNO = strPNOtxt.split(",");
                               if (PartNO.length > 1) {
                                   txt_PartNumber.value = PartNO[0];
                                   txt_SORef.value = PartNO[2];

                                   var Itemcode = new Array();
                                   var strtxt = txt_PartNumberID.value;
                                   Itemcode = strtxt.split(",");
                                   if (Itemcode.length > 1) {
                                       txt_PartNumberID.value = Itemcode[1];
                                       txt_DCSItem_DetailId_Id.value = Itemcode[1];
                                       txt_ItemID.value = Itemcode[1];
                                       var strParam = "";
                                       strParam = fnconcat("DCsaleDetailID", OleDbTypeBigInt, Itemcode[1], 1);
                                       strParam += fnconcat("CU_DCsaleReturnID", OleDbTypeBigInt, hid_id.value, 0);
                                       fnCallWS("DeliveryreturnService", strParam, "GetItemData", fndirectresult)
                                   }
                               }
                           }
                        }
//                          postBackHiddenField(ctrlSecondstr+'HiddenSecondLevel');
                       if (selIndex == 3) {

                           //                         if(trimAll(txtItemId.value)=="") 
                           //                         {                       
                           //                          alert("Enter ItemName");
                           //                          return false;
                           //                         }

                           var PartNO = new Array();
                           var strPNOtxt = txt_Item.value;
                           PartNO = strPNOtxt.split(",");
                           if (PartNO.length > 1) {
                               txt_Item.value.value = PartNO[0];
                               txt_PartNumber.value = PartNO[1];
                               txt_SORef.value = PartNO[2];

                               var Itemcode = new Array();
                               var strtxt = txt_ItemID.value;
                               Itemcode = strtxt.split(",");
                               txt_PartNumberID.value = Itemcode[1];
                               txt_DCSItem_DetailId_Id.value = Itemcode[1];
                               var strParam = "";

                               var strParam = "";
                               strParam = fnconcat("DCsaleDetailID", OleDbTypeBigInt, Itemcode[1], 1);
                               strParam += fnconcat("CU_DCsaleReturnID", OleDbTypeBigInt, hid_id.value, 0);
                               fnCallWS("DeliveryreturnService", strParam, "GetItemData", fndirectresult)

                           }
                       }
                          
                 }


            function fndirectresult(result)
            {
                
                fnGetGridElements();
                var stritemdet = result;
                var stritems = stritemdet.split("^");

                if (stritems.length !=0)
                {
                    fnTruncateDecimal(txtRate);

                    txt_Item.value = stritems[1];
                    txtItemId.value=stritems[2];
                    txtRate.value=custRound(stritems[3],RatePrecision);
                    txtuom.value=stritems[4];
                    txtUOMScale.value=stritems[5];
                    txtuomid.value=stritems[6];
                    txtQty.value=custRound(stritems[7],txtUOMScale.value);
                    txtAmount.value=custRound(stritems[8],RatePrecision); 
                     
                    txt_CR.value=stritems[9];
                  
                    txt_Packing.value = stritems[10];
                    txt_SerialNoType.value = stritems[11];
                    HidSerialType.value=stritems[11];
                    txt_SerialNoName.value=stritems[12];
                    
                    fnTruncateDecimal(txtRate);
                    fnreplacezero(txtRate);
                    ctrlColor();
                }
            }
            
            function ctrlColor()
        {
            fnGetGridElements();
            var rateover = document.getElementById(pageCtrlBaseStr+"hidreateoverride"); 
            if(txt_CR.value=="1")
            {
                txtRate.className=CustomerRateCtrl;
            }
            if(txt_CR.value=="2" )
            {
                txtRate.className=ItemRateCtrl;
            }
            if(txt_CR.value=="4")
            {
            txtRate.className=ChangedRateCtrl;
            }
            if(txt_CR.value=="3")
            {
            txtRate.className=WithOutItemRateCtrl;
            }
        }
        
        function fncolorgrid()
        {
            fnGetGridElements();
            gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
            if (gv_ID!= null)
            {
                for(i=0;i<gv_ID.rows.length;i++)
                {            
                    if (gv_ID.rows[i].cells[16].innerText == "1")
                        gv_ID.rows[i].cells[9].className=CustomerRate;

                    if (gv_ID.rows[i].cells[16].innerText == "2")
                        gv_ID.rows[i].cells[9].className=ItemRate;

                    if (gv_ID.rows[i].cells[16].innerText == "3")
                        gv_ID.rows[i].cells[9].className=WithOutItemRate;

                    if (gv_ID.rows[i].cells[16].innerText == "4")
                        gv_ID.rows[i].cells[9].className=ChangedRate ;
                }
                ctrlColor();
                txtRate.style.cssClass="grid_color";
            }
        }
        
            
            function fnvalidateOfferno()
            {                
                var strerrmsg="";
                fnElements();
                fnGetGridElements();
                
                                    
                if(trimAll(txt_CustomerID.value)=="") 
                    strerrmsg+="Customer Name\n";
                //Stockpoint has to be selected before partnumber umai 20-Dec-2014 
                if (cbo_StockPoint.value=="-1")
                    strerrmsg+="Stock Point\n";
                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    txt_Customer.value="";
                    document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
                    return false;
                }
                txt_Param = document.getElementById(Gridctrlstr+"txt_BillNo_webfnparam")
                txt_Param.value=",'" + txt_CustomerID.value + "','" + hid_id.value + "'";
                
            }
            
            
            function fnvalidatepartnumber(selIndex)
            {
                
               var strerrmsg="";
                fnElements();
                fnGetGridElements();
                
                                    
                if(trimAll(txt_BillNoID.value)=="") 
                    strerrmsg+="DCSales No\n"; 
                    
                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
                if (selIndex =="1")
                {
                if(strerrmsg=="")
                {
                txt_Param = document.getElementById(Gridctrlstr+"txt_PartNumber_webfnparam")
                txt_Param.value=",'" + txt_BillNoID.value + "','" + hid_id.value + "'";
                return true;
                }
                else
                {
                txt_BillNo.focus();
                }
                }
                if (selIndex =="2")
                {
                if(strerrmsg=="")
                {
                txt_Param = document.getElementById(Gridctrlstr+"txt_Item_webfnparam")
                txt_Param.value=",'" + txt_BillNoID.value + "','" + hid_id.value + "'";
                return true;
                }
                else
                {
                txt_BillNo.focus();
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
                    HidInvQty.value="";
                    HidInvPack.value="";
                    HidItemID.value="";
                    HidSIDetailID.value="";
                    HidPartNumber.value="";
                     
                    HidInvQty.value=txtQty.value;
                    HidInvPack.value=txt_Packing.value;
                    HidItemID.value=txtItemId.value;
                    HidPartNumber.value=txt_PartNumber.value;
                            
                    if (trimAll(ddDCSaleItemDetailId.value)=="")
                    {
                       HidSIDetailID.value="0"
                    }
                    else
                    {
                        HidSIDetailID.value=ddDCSaleItemDetailId.value;
                    }
                    HidSerialType.value=txt_SerialNoType.value;
                    postBackHiddenField(ctrlBasestr+"HidSerialNo");
                    return true;
                }
            }

            function fnSeSNoItemValidation()
            {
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
                    document.getElementById(Gridctrlstr+"txt_SONO_id")
                    
                    txtParam=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_webfnparam");
                    txtParam.value =","+ txtItemId.value + "," + txt_SerialNoType.value + "," + cbo_StockPoint.value + "," + document.getElementById(Gridctrlstr+"txt_DCSItem_DetailId_Id").value;
                    
            ////        txtParam.value =","+txtItemId.value + "," + txt_SerialNoType.value + "," + cbo_StockPoint.value + "," + chkShowAllBatch.checked + "," + document.getElementById(Gridctrlstr+"txt_DCSID").value;
                    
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
                    var strQtySplit=UsrCtrlSerialNoID.value;
                    
                    if(strQtySplit!="")
                    {
                        var strQty=strQtySplit.split(":");
                        
                        if(fnIsValidNumber(strQty[1])==true)
                        {
                            txtEHSerialID.value=strQty[0];
                            txtQty.value=strQty[1];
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
                txtQty.value=HidAllowedInvQty.value;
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
                
            function fnSnoAdd()
            {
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
                        
                //        if(trimAll(txtSerialNo.value)=="")
                //                strerrmsg="SerialNo should not be Empty \n";
                        
                        if((trimAll(UsrCtrlSerialNoID.value)=="") || (trimAll(UsrCtrlSerialNoID.value)=="0"))
                            strerrmsg="SerialNo should not be Empty \n";
                                
                        if(trimAll(txt_SnoQty.value)=="")
                            strerrmsg= strerrmsg + "Quantity should not be Empty \n";
                                
                        if (strerrmsg != "")
                        {
                            HidSerialFlag.value="";
                            alert("Enter Valid Data for \n"+ strerrmsg);
                            postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd");
                            return false;
                        }
                    }
                    
                    txt_Packing.value = grdSerialNo.rows.length -1; 
                    HidInvPack.value=grdSerialNo.rows.length -1;
                    HidSerialFlag.value="1";
                }
                else
                {
                    txt_Packing.value = ""; 
                    HidInvPack.value="";
                    HidSerialFlag.value="";
                }
                txtQty.value = txtSerialNoQty;
            //    txt_TransQty.value=txtSerialNoQty;
                //    fnChangeQtyRate(1);
                fnChange(2);
                postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd"); 
            }