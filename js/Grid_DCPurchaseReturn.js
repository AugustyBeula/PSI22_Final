// JScript File
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_" ;
  var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     
  var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;

     
     var txtDCPurchaseID;
     var ddDCPurItemPurDetailId;
     //var txtPartnumber;
     var txtItemId;
     var txtRate;
     var txtQty;
     var txt_uom;
     var txt_uomid;
     var txtAmount;
     var lblMsg;
     var SelItem; 
     var txt_ChangeIndex;    
     var txtDCPurchaseNo; 
     var txtreturnableqty;
     var txt_Uomscale;
     var txtDetailId;
     var txtItem;
     var txtItem_ID;
     var txt_DCPurchaseID;
     var txt_CR;
     var ddDCPurItemPurDetailIdid;
     var txt_PORef;
     
     var txt_BaseRate;
     var txt_BaseQty;
     var txt_BaseUom;
     var txt_BaseUomId;
     var txt_Baseuomscale;
     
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
     var grdSerialNo;
     //var hid_RowStatus;

     var HidPartNumber;
 function fnGetGridElements()
         {
                    txtDCPurchaseNo=document.getElementById(Gridctrlstr+"txt_DCPurchaseNo_txtsearch"); 
                    txtDCPurchaseID=document.getElementById(Gridctrlstr+"txt_DCPurchaseNo_id");
                    txt_DCPurchaseID=document.getElementById(Gridctrlstr+"txt_DCPurchaseID");
                    ddDCPurItemPurDetailId=document.getElementById(Gridctrlstr+"dd_DCPurItem_PurDetailId_txtsearch");
                    ddDCPurItemPurDetailIdid=document.getElementById(Gridctrlstr+"dd_DCPurItem_PurDetailId_id");
                    txtDetailId=document.getElementById(Gridctrlstr+"txt_DetailId");
                    txtItemId=document.getElementById(Gridctrlstr+"txt_Itemid");
                    txtItem=document.getElementById(Gridctrlstr+"txt_Item_txtsearch");
                    txtItem_ID = document.getElementById(Gridctrlstr+"txt_Item_id");
                    txtRate=document.getElementById(Gridctrlstr+"txt_Rate");
                    txtQty=document.getElementById(Gridctrlstr+"txt_Qty");
                    txtuom=document.getElementById(Gridctrlstr+"txt_uom");
                    txtuomid=document.getElementById(Gridctrlstr+"txt_uomid");
                    txtAmount=document.getElementById(Gridctrlstr+"txt_Amount");
                    txtreturnableqty=document.getElementById(Gridctrlstr+"txt_returnableqty");
                    txt_ChangeIndex=document.getElementById(ctrlSecondstr+"txtChangeIndex");
                    txt_Uomscale=document.getElementById(Gridctrlstr+"txt_Uomscale");
                    txt_CR=document.getElementById(Gridctrlstr+"txt_CR");
                    txt_PORef=document.getElementById(Gridctrlstr+"txt_PORef");
                    
                    txt_BaseRate=document.getElementById(Gridctrlstr+"txt_BaseRate");
                    txt_BaseQty=document.getElementById(Gridctrlstr+"txt_BaseQty");
                    txt_BaseUom=document.getElementById(Gridctrlstr+"txt_BaseUom");
                    txt_BaseUomId=document.getElementById(Gridctrlstr+"txt_BaseUomId");
                    txt_Baseuomscale=document.getElementById(Gridctrlstr+"txt_Baseuomscale");
                    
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
                    grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
                    //hid_RowStatus=document.getElementById(ctrlBasestr+"hid_RowStatus");
                    
                    HidPartNumber=document.getElementById(ctrlBasestr+"HidPartNumber"); 
        }
          
         
          
         function fnGridValidate()
            {
         
                     var strerrmsg="";
                     fnElements();
                     fnGetGridElements();
                     fnGridBtnCtrl(false, ctrlstrgrid);
                    
                     var txtSerialNoQty="0.00";

                     if(fnRestrictSplChars()==false)
                        return false;
                               
                    if(trimAll(txtDCPurchaseNo.value)=="") 
                        strerrmsg+="DC Purchase No\n";
                       
                     if(trimAll(ddDCPurItemPurDetailId.value)=="") 
                       strerrmsg+="Part Number\n";
                        
                        
                     if(trimAll(ddDCPurItemPurDetailId.value)!="")    
                     if(trimAll(ddDCPurItemPurDetailIdid.value)=="")
                         strerrmsg+="Part Number\n";      
                    
//                     if(trimAll(txtRate.value)=="") 
//                        strerrmsg+="Rate\n";
                        
                     if(trimAll(txtQty.value)=="") 
                        strerrmsg+="Qty\n";
                        
                     if(parseFloat(txtQty.value)==0) 
                        strerrmsg+="Qty must be greater than zero\n";
                                    
//                     if(trimAll(txtAmount.value)=="") 
//                       strerrmsg+="Amount\n";
                  //    alert("Hai");
//                     if((txt_Packing.value=="") && (txt_SerialNoType.value!="0"))
//                        strerrmsg+="pkg\n";
         
                      if(parseFloat(hidMultiUomController.value)==1) 
                      {
                        if(trimAll(txt_BaseQty.value)=="")
                           strerrmsg+="BaseQty\n";
                           
                        if(trimAll(txt_BaseQty.value)!="") 
                          if(parseFloat(txt_BaseQty.value)==0) 
                            strerrmsg+="BaseQty must be greater then zero\n"; 
                        
                        if(trimAll(txt_BaseRate.value)=="")
                           strerrmsg+="BaseRate\n";
                           
                        if(trimAll(txt_BaseRate.value)!="") 
                          if(parseFloat(txt_BaseRate.value)==0) 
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
                                fnGridBtnCtrl(true, ctrlstrgrid);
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
                    
//                        if(trimAll(txt_SerialNoType.value)=="2")
//                        { 
                            if(parseFloat(txt_Packing.value)!=parseFloat(HidSoPack.value))
                                strerrmsg+="Pkg must be match with SerialNo Pkg\n"; 
//                        }
                    }
                //    }
                                     
                     var lblMsg=document.getElementById("lblmsg");
                     lblMsg.innerText="";
                  
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            fnGridBtnCtrl(true, ctrlstrgrid);
                            return false;
                        }
                    else {
                        HidSerialFlag.value="";
                        hid_RowEdit.value = "0";
                        fnTruncateDecimal(txtAmount);
                        fnTruncateDecimal(txtRate);
                        fnTruncateDecimal(txtQty);
                        txtQty.value=custRound(txtQty.value,txt_Uomscale.value);
                        txtRate.value=custRound(txtRate.value,RatePrecision);
                        txtAmount.value=custRound(txtAmount.value,RatePrecision);
                        HidAllowedSoQty.value ="";
                        HidSerialFlag.value ="";                        
                        return true;
                   }
            }
        
        
        function fnChange(flag)
        {
            var strerrmsg="";
            fnGetGridElements();
            if(flag=="1")
                {
                if(trimAll(txtRate.value)=="") 
                    txtRate.value=="";
                    else if(parseFloat(txtRate.value)!=0)
                    txtRate.value=custRound(txtRate.value,RatePrecision);
                    txt_CR.value="3";
                    //                    if(trimAll(txtRate.value)==0) 
                    //                    strerrmsg+="Rate must be greater then Zero\n"  
                    if(fnIsValidNumber(txtRate.value)==false)
                        {
                            txtRate.value="";
                            txtAmount.value="";
                            return false;
                        } 
                    if(txt_BaseUomId.value!=txtuomid.value)
                      {
                        txt_BaseRate.value="0";
                        txt_BaseQty.value="0";
                      }
                    else
                      {
                        txt_BaseRate.value=custRound(txtRate.value,RatePrecision);
                        txt_BaseQty.value=custRound(txtQty.value,txt_Baseuomscale.value);
                      }  

                }
           if(flag=="2")
                { 
                    if(trimAll(txtQty.value)=="") 
                    strerrmsg+="Qty\n"

                    if(trimAll(txtQty.value)!="")    
                    if(trimAll(txtQty.value)==0) 
                    strerrmsg+="Qty must be greater then zero\n";  
                    if(parseFloat(txtQty.value)!=0)
                    txtQty.value=custRound(txtQty.value,txt_Uomscale.value);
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
                     if(txt_BaseUomId.value!=txtuomid.value)
                      {
                        txt_BaseRate.value="0";
                        txt_BaseQty.value="0";
                      }
                    else
                      {
                        txt_BaseRate.value=custRound(txtRate.value,RatePrecision);
                        txt_BaseQty.value=custRound(txtQty.value,txt_Baseuomscale.value);
                      }      
                          
                }

            fnTruncateDecimal(txtRate);
            fnTruncateDecimal(txtQty);
            fnreplacezero(txtQty);

            if(trimAll(strerrmsg)=="")
            txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
            
//            txt_BaseRate.value = stritems[12];
//            txt_BaseQty.value = stritems[16];
//                                
            if(txt_BaseUomId.value!=txtuomid.value)
              {   
                 if(parseFloat(txt_BaseQty.value) >0)
                  {
                    txt_BaseQty.value=custRound(txt_BaseQty.value,txt_Baseuomscale.value); 
                    txt_BaseRate.value=txtAmount.value/txt_BaseQty.value;
                    txt_BaseRate.value=custRound(txt_BaseRate.value,RatePrecision);
                  }
                 else
                  {
                    txt_BaseRate.value="0";
                    txt_BaseQty.value="0";
                  }  
                }
             else
                {
                   txt_BaseRate.value=custRound(txtRate.value,RatePrecision);
                   txt_BaseQty.value=custRound(txtQty.value,txt_Baseuomscale.value);
                }
                
            fnTruncateDecimal(txt_BaseRate);
            fnTruncateDecimal(txt_BaseQty);
            fnreplacezero(txt_BaseQty);
            
            if(strerrmsg!="")
            {
            alert("Enter Valid Data for.\n" +strerrmsg);
            return false;
            }
            else
            ctrlColor();
            if(fnIsValidNumber(txtAmount.value)==false)
            txtAmount.value="";
            
            return true;
        }
        

          
                 function fnSelectItem(selIndex)
                   {
                     
                        fnGetGridElements();
                        txt_ChangeIndex.value=selIndex;
                                                
                        if(selIndex==1)
                        {
                         if(trimAll(txtDCPurchaseNo.value)=="")
                            {  
                                alert("Enter DC Purchase Number");
                                return false;
                            }
                            
                        //  postBackHiddenField(ctrlSecondstr+'HiddenSecondLevel'); 
                         //  ddDCPurItemPurDetailId.focus();
                         }
                     
                        if (selIndex == 2) {
                            if (trimAll(txtDCPurchaseNo.value) == "") {
                                alert("Enter DC Purchase Number");
                                return false;
                            }
                            if (ddDCPurItemPurDetailId.value == "-1") {
                                alert("Select an Item");
                                return false;
                            }
                            else {
                                fnElements();

                                //Nathan                           
                                //                                var PONOID = txtDCPurchaseNo.value;
                                //                                var PONOIDCode=PONOID.split("/")
                                //                                txtDCPurchaseNo.value=PONOIDCode[0];
                                //Nathan                           

                                var Itemcode = new Array();
                                var strtxt = ddDCPurItemPurDetailId.value;
                                Itemcode = strtxt.split(",");
                                if (Itemcode.length > 1) {
                                    ddDCPurItemPurDetailId.value = Itemcode[0];
                                    txt_PORef.value = Itemcode[2];
                                    //  txt_DCPurchaseID.value= Itemcode[1];   
                                    var strParam = "";
                                    strParam = fnconcat("DCPurchaseDetailID", OleDbTypeVarChar, ddDCPurItemPurDetailIdid.value, 1);
                                    strParam += fnconcat("DCPurchaseReturnID", OleDbTypeInteger, hid_id.value, 0);
                                    fnCallWS("DcPurReturnService", strParam, "fn_GetItemData", "fn_RetItemDet")
                                }
                            }
                        }
                         
                        if (selIndex == 3) {
                            if (trimAll(txtDCPurchaseNo.value) == "") {
                                alert("Enter DC Purchase Number");
                                return false;
                            }
                            if (ddDCPurItemPurDetailId.value == "-1") {
                                alert("Select an Item");
                                return false;
                            }
                            else {
                                fnElements();
                                var Itemcode = new Array();
                                var strtxt = txtItem.value;
                                Itemcode = strtxt.split(",");
                                if (Itemcode.length > 1) {
                                    ddDCPurItemPurDetailId.value = Itemcode[1];
                                    ddDCPurItemPurDetailIdid.value = txtItem_ID.value;
                                    txtItem.value = Itemcode[0];
                                    txt_PORef.value = Itemcode[2];
                                    //  txt_DCPurchaseID.value= Itemcode[1];   
                                    var strParam = "";
                                    strParam = fnconcat("DCPurchaseDetailID", OleDbTypeVarChar, txtItem_ID.value, 1);
                                    strParam += fnconcat("DCPurchaseReturnID", OleDbTypeInteger, hid_id.value, 0);
                                    fnCallWS("DcPurReturnService", strParam, "fn_GetItemData", "fn_RetItemDet")
                                }
                            }
                        }
                 }
                 
       
        function fn_RetItemDet(result)
            {
            
                fnGetGridElements();
                var stritemdet = result;
                var stritems = stritemdet.split("^");
                var rateover = document.getElementById(pageCtrlStr+"hidreateoverride"); 
                 if (stritems.length !=0)
                    {
                        if(rateover.value=="0")
                        {       
                            txtRate.disabled=true;
                            //txtRate.className="txtbox_bold";
                        } 
                            fnTruncateDecimal(txtRate);
                            //txtDCPurchaseID.value=stritems[0];  
                            txt_DCPurchaseID.value=stritems[0];   
                            txtItem.value = stritems[3]; 
                            //txtItem_Id.value = stritems[2];
                            txtItemId.value = stritems[2];
                            txtRate.value = stritems[4];
                            txt_Uomscale.value = stritems[5];
                            txtuom.value = stritems[6];
                            txtuomid.value = stritems[7];
                            txtQty.value = stritems[8];
                            txtAmount.value= stritems[9];
                            txtDetailId.value= stritems[10];
                            txt_CR.value= stritems[11];                            
                            txt_Packing.value=stritems[17];
                            txt_SerialNoType.value=stritems[18];
                            HidSerialType.value=stritems[18];
                            txt_SerialNoName.value=stritems[19];
        
                            //doubt
                            txtDetailId="0";
                             //doubt
                             //Ramakrishnan for MultiUom Concept Assiging Base Qty,Rate,Uom Related 09-Aug-2011
                             txt_BaseUom.value = stritems[14];
                             txt_BaseUomId.value = stritems[15];
                             txt_Baseuomscale.value = stritems[13];
                             if(txt_BaseUomId.value!=txtuomid.value)
                              {
//                                txt_BaseRate.value = stritems[12];
                                txt_BaseQty.value = stritems[16];
                                txt_BaseQty.disabled=false;
                              }
                            else
                              {
//                               txt_BaseRate.value = stritems[4];
                               txt_BaseQty.value = stritems[8];
                               txt_BaseQty.disabled=true;
                              }
                              
                            fnreplacezero(txtRate);
                            fnreplacezero(txtQty);
                            fnreplacezero(txt_BaseRate);
                            fnreplacezero(txt_BaseQty);
                            fnreplacezero(txtAmount);
                            txtQty.value=custRound(txtQty.value,txt_Uomscale.value);
                            txtRate.value=custRound(txtRate.value,RatePrecision);
                            txt_BaseQty.value=custRound(txt_BaseQty.value,txt_Baseuomscale.value);
//                            txt_BaseRate.value=custRound(txt_BaseRate.value,RatePrecision);
                            //txtAmount.value=custRound(txtAmount.value,RatePrecision);
                            var qt=txtQty.value;
                            var rt=txtRate.value;
                            var amt=parseFloat(rt)*parseFloat(qt)
                            var bqt=txt_BaseQty.value;
                            if (parseFloat(bqt)>0)
                               var brt=((parseFloat(rt)*parseFloat(qt))/parseFloat(bqt))
                            else
                               var brt=0
                             
                            txt_BaseRate.value=custRound(String(brt),RatePrecision);
                            txtAmount.value=custRound(String(amt),RatePrecision);
                              
                            ctrlColor();
                            fnTruncateDecimal(txtRate);
                            fnTruncateDecimal(txtQty);
                            fnTruncateDecimal(txt_BaseRate);
                            fnTruncateDecimal(txt_BaseQty);
                            fnTruncateDecimal(txtAmount);
                            fnreplacezero(txtRate);
                            fnreplacezero(txtQty);
                            fnreplacezero(txt_BaseRate);
                            fnreplacezero(txt_BaseQty);
                            fnreplacezero(txtAmount);
                            //hid_RowStatus.value="0";
                    }
                    
            }



        function ctrlColor()
            {
                fnGetGridElements();
                var rateover = document.getElementById(pageCtrlStr+"hidreateoverride"); 
                if(txt_CR.value=="1" )
                {
                 //   txtRate.className=ItemRateCtrl;
                    if(rateover.value=="1")
                        txtRate.disabled=false;
                    else
                        txtRate.disabled=true;
                }
                if(txt_CR.value=="3")
                {
                    txtRate.className=ChangedRateCtrl;
                    if(rateover.value=="1")
                        txtRate.disabled=false;
                    else
                        txtRate.disabled=true;
                }
                if(txt_CR.value=="2")
                {
                    txtRate.className=WithOutItemRateCtrl;
                    if(rateover.value=="1")
                        txtRate.disabled=false;
                    else
                        txtRate.disabled=true;
               }
            }
            
            
            
            
              function fnFormatGrid()
            {
               
                fnGetGridElements();
                var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
                var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
//                var gv_ID=document.getElementById(ctrlstrgrid+"GV_IdeaGrid");
//                if(gv_ID!=null)
//                {
                if(trimAll(hid_GridFormat.value)!="")
                {
                var strData =hid_GridFormat.value  
                fnFormatIdeaGrid(ctrlstr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
                }
             //   }
                var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
                if(hidActiveCtrlColorReQ.value=="1")
                fncolorgrid();
                ctrlColor();
                fn_SetCtrlColors();
                fnload(1);
                if(ddDCPurItemPurDetailId.length==2)
                {
                fnSelectItem(2);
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
                        if (gv_ID.rows[i].cells[14].innerText == "1")
                         //  gv_ID.rows(i).cells(10).className=CustomerRate;
                         gv_ID.rows[i].cells[8].className=ItemRate;
                         

                        if (gv_ID.rows[i].cells[14].innerText == "2")
                           //gv_ID.rows(i).cells(10).className=ItemRate;
                           gv_ID.rows[i].cells[8].className=WithOutItemRate;
                           

                        if (gv_ID.rows[i].cells[14].innerText == "3")
                           // gv_ID.rows(i).cells(10).className=WithOutItemRate;
                           gv_ID.rows[i].cells[8].className=ChangedRate;

                        if (gv_ID.rows[i].cells[14].innerText == "4")
                            gv_ID.rows[i].cells[8].className=ChangedRate ;
                    }
                    ctrlColor();
                    txtRate.style.cssClass="grid_color";
                }
            }
                
                
             
            
            function fnvalidatepartnumber()
            {
            
            
            }
            
            
        function fnvalidDCNumber()
            {
            fnElements();
            fnGetGridElements();
            var strerrmsg = "";

            if(document.getElementById(pageCtrlStr+"usrctrlSupplier_id").value == "")
                {
                   strerrmsg+="Supplier\n";       
                }
            //Stockpoint selected before selecting purchasereturn no umai 20-dec-2014    
            if (cbo_StockPoint.value == "-1")
                   strerrmsg+="StockPoint\n";  

            if (strerrmsg != "")
                {
                    alert("Enter following details\n" + strerrmsg);
                    if(document.getElementById(pageCtrlStr+"usrctrlSupplier_id").value == "")
                    document.getElementById(pageCtrlStr+"usrctrlSupplier_txtsearch").focus();
                    //  fnclearCtrl();
                    return false;
                }
            else
                {   
                    //                        var Itemcode = new Array();
                    //                        var strtxt=ddDCPurItemPurDetailId.value;
                    //                        Itemcode = strtxt.split(":");
                    //                        txtDetailId.value = Itemcode[1];    
                    //                        var strParam="";
                    //                        strParam +=fnconcat("SupplierID", OleDbTypeInteger, txt_Supplierid.value,1);
                    //                        strParam +=fnconcat("DCPurchaseReturnID" , OleDbTypeInteger, hid_id.value,1);
                    //                        fnCallWS("DcPurReturnService",strParam,"fnGetDCPurchaseList","fn_RetItemDet")    

                    txt_Param=document.getElementById(Gridctrlstr+"txt_DCPurchaseNo_webfnparam");
                    txt_Supplierid=document.getElementById(pageCtrlStr+"usrctrlSupplier_id");
                    txt_Param.value="," + txt_Supplierid.value +","+ hid_id.value+ ",'" + txt_reqdt.value + "'"
                    return true;
                }
        }
        
        
        
       function fnvalidatepartnumberCHK()
        {
        fnElements();
       fnGetGridElements();        
         
                                 
     var strerrmsg = "";
     
      if(document.getElementById(pageCtrlStr+"usrctrlSupplier_id").value == "")
      {
        strerrmsg+="Supplier\n";       
      }
      
      if(document.getElementById(Gridctrlstr+"txt_DCPurchaseNo_id").value == "")
       {
           strerrmsg+="DC Purchase No\n";  
       }
      
       if (strerrmsg != "")
       {
        alert("Enter following details\n" + strerrmsg);
        
        
          if(document.getElementById(pageCtrlStr+"usrctrlSupplier_id").value == "")
        {
        document.getElementById(pageCtrlStr+"usrctrlSupplier_txtsearch").focus();
        }
        else
        {
        
        if(document.getElementById(Gridctrlstr+"txt_DCPurchaseNo_id").value == "")
        {
            txtDCPurchaseNo.value="";
            document.getElementById(Gridctrlstr+"txt_DCPurchaseNo_txtsearch").focus();
        }
        }
      
        return false;
        
      
      
      
      
//      
//       if (strerrmsg != "")
//    {
//        alert("Enter following details\n" + strerrmsg);
//        if(document.getElementById(pageCtrlStr+"txt_DCPurchaseNo_id").value == "")
//        {
//            document.getElementById(pageCtrlStr+"txt_DCPurchaseNo_txtsearch").focus();
//        }
//        return false;
    }
    else
    {       
    
        txt_Param=document.getElementById(Gridctrlstr+"dd_DCPurItem_PurDetailId_webfnparam");
        txt_Supplierid=document.getElementById(pageCtrlStr+"usrctrlSupplier_id");
        txtDCPurchaseNo=document.getElementById(Gridctrlstr+"txt_DCPurchaseNo_txtsearch"); 
        txt_Param.value=",'" + txtDCPurchaseNo.value + "',"+ txt_Supplierid.value +","+ hid_id.value;
      
        return true;
   
    }
}

       function validatepartnumber()
        {
        fnElements();
       fnGetGridElements();        
         
                                 
     var strerrmsg = "";
     
      if(document.getElementById(pageCtrlStr+"usrctrlSupplier_id").value == "")
      {
        strerrmsg+="Supplier\n";       
      }
      
      if(document.getElementById(Gridctrlstr+"txt_DCPurchaseNo_id").value == "")
       {
           strerrmsg+="DC Purchase No\n";  
       }
      
       if (strerrmsg != "")
       {
        alert("Enter following details\n" + strerrmsg);
        
        
          if(document.getElementById(pageCtrlStr+"usrctrlSupplier_id").value == "")
        {
        document.getElementById(pageCtrlStr+"usrctrlSupplier_txtsearch").focus();
        }
        else
        {
        
        if(document.getElementById(Gridctrlstr+"txt_DCPurchaseNo_id").value == "")
        {
            txtDCPurchaseNo.value="";
            document.getElementById(Gridctrlstr+"txt_DCPurchaseNo_txtsearch").focus();
        }
        }
      
        return false;
        
      
      
      
      
//      
//       if (strerrmsg != "")
//    {
//        alert("Enter following details\n" + strerrmsg);
//        if(document.getElementById(pageCtrlStr+"txt_DCPurchaseNo_id").value == "")
//        {
//            document.getElementById(pageCtrlStr+"txt_DCPurchaseNo_txtsearch").focus();
//        }
//        return false;
    }
    else
    {       
    
        txt_Param=document.getElementById(Gridctrlstr+"txt_Item_webfnparam");
        txt_Supplierid=document.getElementById(pageCtrlStr+"usrctrlSupplier_id");
        txtDCPurchaseNo=document.getElementById(Gridctrlstr+"txt_DCPurchaseNo_txtsearch"); 
        txt_Param.value=",'" + txtDCPurchaseNo.value + "',"+ txt_Supplierid.value +","+ hid_id.value;
      
        return true;
   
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
        HidPartNumber.value=ddDCPurItemPurDetailId.value;
        
        if (trimAll(txtDetailId.value)=="")
        {
           HidSODetailID.value="0"
        }
        else
        {
            HidSODetailID.value=txtDetailId.value;
        }
//        if(hid_RowStatus.value!="1")
//        {
//        window.showModalDialog("../General/SnoFileUploader.aspx?SessNam=DCPurRetSNoAry","#1","dialogHeight:200px; dialogWidth:300px;"+"edge: Raised; center: Yes;" + 
//                           "help: No; resizable: Yes; status: No;");
//        }
        HidSNoType.value=txt_SerialNoType.value;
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
        
        txtParam=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_webfnparam");
////        txtParam.value =","+txtItemId.value + "," + txt_SerialNoType.value + "," + cbo_StockPoint.value + "," + chkShowAllBatch.checked + "," + txtDetailId.value;
        txtParam.value =","+ txtItemId.value + "," + txt_SerialNoType.value + "," + cbo_StockPoint.value + "," + txtDCPurchaseID.value + "," + txtDetailId.value;
        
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
        txtSerialNo.value = UsrCtrlSerialNo.value;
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

    lblQtyErrMsg=document.getElementById(ctrlBasestr+"lblQtyErrMsg");        
    lblQtyErrMsg.value ="";
    
    fnGetGridElements();
    var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
    
    pnlSerialNo=document.getElementById(ctrlBasestr+"pnlSerialNo");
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
            
            txt_SnoHidQuantity=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_HidQuantity");
            
    //        if(trimAll(txtSerialNo.value)=="")
    //                strerrmsg="SerialNo should not be Empty \n";
            
            if((trimAll(UsrCtrlSerialNoID.value)=="") || (trimAll(UsrCtrlSerialNoID.value)=="0"))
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
    fnChange();
    postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd"); 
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

    if(document.getElementById(Gridctrlstr+"txt_DCPurchaseNo_id").value == "")
    {
        strerrmsg+="DC Purchase No\n";  
    }

    if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        if(document.getElementById(pageCtrlStr+"usrctrlSupplier_id").value == "")
        {
            document.getElementById(pageCtrlStr+"usrctrlSupplier_txtsearch").focus();
        }
        else
        {
            if(document.getElementById(Gridctrlstr+"txt_DCPurchaseNo_id").value == "")
            {
                txtDCPurchaseNo.value="";
                document.getElementById(Gridctrlstr+"txt_DCPurchaseNo_txtsearch").focus();
            }
        }
        return false;
    }
    else
    {       
        txt_Param=document.getElementById(Gridctrlstr+"txt_Item_webfnparam");
        txt_Supplierid=document.getElementById(pageCtrlStr+"usrctrlSupplier_id");
        txtDCPurchaseNo=document.getElementById(Gridctrlstr+"txt_DCPurchaseNo_txtsearch"); 
        txt_Param.value=",'" + txtDCPurchaseNo.value + "',"+ txt_Supplierid.value +","+ hid_id.value;
        return true;
    }
}