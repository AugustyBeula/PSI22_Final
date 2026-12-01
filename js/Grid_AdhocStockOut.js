//// JScript File
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
var ctrlBasestr=masterctrl +"_" + contentholder+"_" ;
var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     

    var txt_PartNumber;
    var txt_PartNumberID;
    var txt_Item;
    var txt_ItemID;
    var txt_Rate;
    var txt_qty;
    var txt_UOM;
    var txt_uomid;
    var txt_Amount;
    var txt_UOMScale;
    var txt_DueDate;
    var txt_AdhocStockInID;
    var txt_AdhocStockInDetailID;
    var txt_AdhocStockOutDetailID;
    var txt_DelFlg;
    var hidAdhocStkOutBranch;
    var txt_ItemDescription;
    
    var txt_Packing;
    var txt_SerialNoType;
    var HidSerialFlag;
    var HidAllowedSNQty;
    var hidAdhocStkOutPack;
    var hid_RowEdit;
    var hidShowAllItems;
    var HidItemID;
    var HidStkInBDetailID;
    var HidSNoType;
    var HidSerialType;
    var HidAdSIQty;
    var chkShowAllBatch;
    var grdSerialNo;
    var txt_SerialNoName;
    var hid_RowStatus;

        function fnGetGridElements()
        {
            
            txt_PartNumber = document.getElementById(Gridctrlstr + "txt_PartNumber_txtsearch");
            txt_PartNumberID = document.getElementById(Gridctrlstr + "txt_PartNumber_id");
            txt_Item = document.getElementById(Gridctrlstr + "txt_Item_txtsearch");
            txt_ItemDescription = document.getElementById(Gridctrlstr + "txt_Desc");
            txt_ItemID = document.getElementById(Gridctrlstr + "txt_ItemID");
            txt_Rate = document.getElementById(Gridctrlstr + "txt_Rate");
            txt_qty = document.getElementById(Gridctrlstr + "txt_qty");
            txt_UOM = document.getElementById(Gridctrlstr + "txt_UOM");
            txt_uomid = document.getElementById(Gridctrlstr + "txt_uomid");
            btn_item = document.getElementById(Gridctrlstr + "btn_Item");
            txt_Amount = document.getElementById(Gridctrlstr + "txt_Amount");
            txt_UOMScale = document.getElementById(Gridctrlstr + "txt_UOMScale");
            txt_DueDate = document.getElementById(Gridctrlstr + "txt_DueDate");
            txt_AdhocStockInID = document.getElementById(Gridctrlstr + "txt_AdhocStockInID");
            txt_AdhocStockInDetailID = document.getElementById(Gridctrlstr + "txt_AdhocStockInDetailID");
            txt_AdhocStockOutDetailID = document.getElementById(Gridctrlstr + "txt_AdhocStockOutDetailID");
            txt_DelFlg = document.getElementById(Gridctrlstr + "txt_DelFlg");
            txt_ChangeIndex=document.getElementById(ctrlSecondstr+ "txtChangeIndex");
            hidAdhocStkOutBranch = document.getElementById(ctrlBasestr + "hidAdhocStkOutBranch");
            
            txt_Packing = document.getElementById(Gridctrlstr + "txt_Packing");
            txt_SerialNoType = document.getElementById(Gridctrlstr + "txt_SerialNoType");

            HidSerialFlag = document.getElementById(ctrlBasestr + "HidSerialFlag");
            HidAllowedSNQty = document.getElementById(ctrlBasestr + "HidAllowedSNQty");
            hidAdhocStkOutPack = document.getElementById(ctrlBasestr + "hidAdhocStkOutPack");
            hid_RowEdit = document.getElementById(ctrlBasestr + "hid_RowEdit");
            hidShowAllItems = document.getElementById(ctrlBasestr + "hidShowAllItems");
            HidItemID = document.getElementById(ctrlBasestr + "HidItemID");
            HidStkInBDetailID = document.getElementById(ctrlBasestr + "HidStkInBDetailID");
            HidSNoType = document.getElementById(ctrlBasestr + "HidSNoType");
            HidSerialType = document.getElementById(ctrlBasestr + "HidSerialType");
            HidAdSIQty = document.getElementById(ctrlBasestr + "HidAdSIQty");
            chkShowAllBatch = document.getElementById(ctrlBasestr + "chkShowAllBatch");
            grdSerialNo = document.getElementById(ctrlBasestr + "grdSerialNo");
            txt_SerialNoName = document.getElementById(Gridctrlstr + "txt_SerialNoName");
            hid_RowStatus = document.getElementById(ctrlBasestr + "hid_RowStatus");

        }


        function fnGridValidate()
        {
       
            var strerrmsg="";
            fnGetGridElements();
            fnElements();
            var txtSerialNoQty="0.00";
            var txt_SnoQty="";
       
        if(fnRestrictSplChars()==false)
          return false;

            if(trimAll(txt_SupplierID.value)=="")
                txt_SupplierID.value="0";

            if(cboDeliveryTo.value=="1") 
                if(trimAll(txt_SupplierID.value)=="0")
                    strerrmsg+="Supplier Name\n";

            if(cboDeliveryTo.value=="2") 
                if(trimAll(txt_SupplierID.value)=="0")
                    strerrmsg+="Customer Name\n";

            if(cboDeliveryTo.value=="3") 
                if(trimAll(txt_SupplierID.value)=="0")
                    strerrmsg+="Executive Name\n";

            if(cboDeliveryTo.value=="4") 
                if(trimAll(txtName.value)=="")
                    strerrmsg+="Others Name\n";

            if(trimAll(txt_PartNumberID.value)=="")
                strerrmsg+="Part Number \n";
                
                 var tr = txt_ItemDescription.value.length
            if (tr > 2000)
                strerrmsg += "Description length with in 2000 Characters \n";

            if(trimAll(txt_Rate.value)=="")
                txt_Rate.value="0.00";

            if(trimAll(txt_Rate.value)=="0.00")
                strerrmsg+="Rate Should be Greater than 0 \n";

            if(trimAll(txt_qty.value)=="")
                txt_qty.value="0";

            if(trimAll(txt_qty.value)=="0")
                strerrmsg+="Qty Should be Greater than 0 \n";

            if(trimAll(cboType.value)==2)
            { 
                if(trimAll(txt_DueDate.value)=="") 
                strerrmsg+="Due Date\n";

                if(trimAll(txt_DueDate.value)!="") 
                {
                    var retval =validateDateddMMMyyyy(trimAll(txt_DueDate.value));
                    if(retval==false) 
                    strerrmsg+="Due Date format DD-MMM-YYYY(01-Jan-2008)\n";
                }
                if(trimAll(txtDate.value)!="" && trimAll(txt_DueDate.value)!="" ) 
                    if(fnCompareDt(txtDate.value,txt_DueDate.value)==1)
                        strerrmsg+="Ad-hoc Stock OUT DueDate should be Greater than or Equal to Current Date\n";
            }
            if ((grdSerialNo!= null) && (txt_SerialNoType.value!="0"))
    {
        
        if (parseFloat(txt_qty.value) != parseFloat(HidAllowedSNQty.value))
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
     
            if(trimAll(UsrCtrlSerialNoID.value)=="" || trimAll(UsrCtrlSerialNoID.value)=="0" || trimAll(txtSerialNo.value)=="")
                    strerrmsg+= "SerialNo should not be Empty \n";
                    
            if(trimAll(txt_SnoQty.value)=="")
                    strerrmsg+= "Quantity should not be Empty \n";
                    
            if (strerrmsg != "")
            {
            
                alert("Enter Valid Data for \n"+ strerrmsg);
    //            postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd");
                return false;
            }
        }
    
    } 
    
    if(trimAll(txt_SerialNoType.value)!="0")
    {
        if (parseFloat(txt_qty.value) != parseFloat(HidAllowedSNQty.value))
           strerrmsg+="Qty must be match with SerialNo Qty\n";
    
        if(trimAll(txt_SerialNoType.value)=="2")
        { 
            if(parseFloat(txt_Packing.value)!=parseFloat(hidAdhocStkOutPack.value))
                strerrmsg+="Pkg must be match with SerialNo Pkg\n"; 
        }
    }


            if(strerrmsg!="")
            {
                txt_Amount.value =parseFloat(txt_Rate.value) * parseFloat(txt_qty.value);
                fnreplacezero(txt_Rate);
                fnreplacezero(txt_qty);
                fnreplacezero(txt_Amount);
                if(fnIsValidNumber(txt_Amount.value)==false)
                    txt_Amount.value="";
                alert("Enter Valid Data for.\n" +strerrmsg);
                return false;
            }
            else
                return true;
        }


//////        function fnChange(flag)
//////        {
//////            var strerrmsg="";
//////            fnGetGridElements();

//////            if(flag==1)
//////            {
//////                if(trimAll(txt_Rate.value)=="")
//////                    txt_Rate.value="0";

//////                if(trimAll(txt_Rate.value)=="0")
//////                    strerrmsg+="Rate Should be Greater than 0 \n";

////////                if(parseFloat(txt_Rate.value)!=0)
////////                    txt_Rate.value=custRound(txt_Rate.value,RatePrecision);
//////                    
//////                if(strerrmsg!="")
//////                {
//////                    txt_Amount.value =parseFloat(txt_Rate.value) * parseFloat(txt_qty.value);
//////                    fnreplacezero(txt_Rate);
//////                    alert("Enter Valid Data for.\n" +strerrmsg);
//////                    return false;
//////                }
//////                if(strerrmsg=="")
//////                {
//////                    txt_Amount.value =parseFloat(txt_Rate.value) * parseFloat(txt_qty.value);
//////                    txt_Amount.value=custRound(txt_Amount.value,RatePrecision);
//////                    fnreplacezero(txt_Rate);
//////                    fnreplacezero(txt_qty);
//////                    fnreplacezero(txt_Amount);
//////                    if(fnIsValidNumber(txt_Amount.value)==false)
//////                        txt_Amount.value="";
//////                    return true;
//////                }
//////            }
//////            if(flag==2)
//////            {
//////                if(trimAll(txt_qty.value)=="")
//////                    txt_qty.value="0";
//////                if(trimAll(txt_qty.value)=="0")
//////                    strerrmsg+="Qty Should be Greater than 0 \n";
//////                if(strerrmsg!="")
//////                {
//////                    txt_Amount.value =parseFloat(txt_Rate.value) * parseFloat(txt_qty.value);
//////                    fnreplacezero(txt_Rate);
//////                    fnreplacezero(txt_qty);
//////                    fnreplacezero(txt_Amount);
//////                    if(fnIsValidNumber(txt_Amount.value)==false)
//////                        txt_Amount.value="";
//////                    alert("Enter Valid Data for.\n" +strerrmsg);
//////                    return false;
//////                }
//////                if(strerrmsg=="")
//////                {
//////                    txt_qty.value=custRound(txt_qty.value,txt_UOMScale.value);
//////                    txt_Amount.value =parseFloat(txt_Rate.value) * parseFloat(txt_qty.value);
//////                    txt_Amount.value=custRound(txt_Amount.value,RatePrecision);
//////                    fnreplacezero(txt_Rate);
//////                    fnreplacezero(txt_qty);
//////                    fnreplacezero(txt_Amount);
//////                    if(fnIsValidNumber(txt_Amount.value)==false)
//////                        txt_Amount.value="";
//////                    return true;
//////                }
//////            }
//////        }



function fnChange(flag)
{
    var strerrmsg="";
    fnGetGridElements();
    fnElements();

    if(flag==1)
    {
        if(trimAll(txt_Rate.value)=="")
            txt_Rate.value="0";

        if(trimAll(txt_Rate.value)=="0")
            strerrmsg+="Rate Should be Greater than 0 \n";

        if(strerrmsg!="")
        {
            txt_Amount.value =parseFloat(txt_Rate.value) * parseFloat(txt_qty.value);
            fnreplacezero(txt_Rate);
            alert("Enter Valid Data for.\n" +strerrmsg);
            return false;
        }
        if(strerrmsg=="")
        {
            txt_Amount.value =parseFloat(txt_Rate.value) * parseFloat(txt_qty.value);
            txt_Amount.value=custRound(txt_Amount.value,RatePrecision);
            fnreplacezero(txt_Rate);
            fnreplacezero(txt_qty);
            fnreplacezero(txt_Amount);
            if(fnIsValidNumber(txt_Amount.value)==false)
                txt_Amount.value="";
            return true;
        }
    }
    if(flag==2)
    {
        if(trimAll(txt_qty.value)=="")
            txt_qty.value="0";
        if(trimAll(txt_qty.value)=="0")
            strerrmsg+="Qty Should be Greater than 0 \n";
            
        if(strerrmsg!="")
        {
            txt_Amount.value =parseFloat(txt_Rate.value) * parseFloat(txt_qty.value);
            fnreplacezero(txt_Rate);
            fnreplacezero(txt_qty);
            fnreplacezero(txt_Amount);
            if(fnIsValidNumber(txt_Amount.value)==false)
                txt_Amount.value="";
            alert("Enter Valid Data for.\n" +strerrmsg);
            return false;
        }
        if(strerrmsg=="")
        {
            if(parseFloat(txt_qty.value)>0)
            {
                strParam =fnconcat("itemID" , OleDbTypeInteger  ,txt_ItemID.value,1);
                strParam +=fnconcat("Date" , OleDbTypeDBDate  ,txtDate.value,1);
                fnCallWS("AdhocStockOutService",strParam,"GetCommanRate",directresultCommanRate)


                strParam =fnconcat("itemID" , OleDbTypeInteger  ,txt_ItemID.value,1);
                strParam +=fnconcat("Qty" , OleDbTypeNumeric  ,txt_qty.value,1);
                strParam +=fnconcat("StockPointID" , OleDbTypeInteger  ,cboStockpoint.value,1);
                strParam +=fnconcat("VoucherID" , OleDbTypeBigInt  ,hid_id.value,0);
                fnCallWS("AdhocStockOutService",strParam,"GetCostPrice",directresultCostPrice)
            }
            
            txt_Amount.value = parseFloat(txt_Rate.value) * parseFloat(txt_qty.value);
            
            if(fnIsValidNumber(txt_Amount.value)==false)
            {
                txt_Amount.value="";
            }
            
            if(trimAll(hidreateoverride.value)=="1")
                txt_Rate.disabled=false;
            else
                txt_Rate.disabled=true;
                        
            return true
        }
        
    }
    if(flag==3)
    {
    txt_Amount.value = parseFloat(txt_Rate.value) * parseFloat(txt_qty.value);
    return true;
    }
}

function directresultCommanRate(result)
{
    fnGetGridElements();
    strsalFRRate = result;//stritemdet.split("^");
//    txt_Rate.value=strsalFRRate;
}

function directresultCostPrice(result)
{
    fnGetGridElements();
    fnElements();
    stritemdet = result;
    strSalStock = stritemdet.split(",");
    var strSaleRate="";
    var GridBtnAdd =document.getElementById(pageCtrlStr + "GridView_btnAdd");
            
    if(parseFloat(txt_qty.value)>parseFloat(strSalStock[1]))
    {
    //Nathan 8-Jan-2010
        alert("Qty ("+ txt_qty.value + " ) Should be <= Stock Qty (" + custRound(strSalStock[1],txt_UOMScale.value) +" )");
        if(trimAll(hidreateoverride.value)=="1")
            txt_Rate.disabled=false;
        else
            txt_Rate.disabled=true;
        return false;
    }
    
    
    if (hidAdhocStkOutBranch.value == "1")
        txt_Rate.value=strsalFRRate;
    else if (hidAdhocStkOutBranch.value == "2")
        txt_Rate.value = parseFloat(strSalStock[0]);
    else if (hidAdhocStkOutBranch.value == "3")
    {
    
        if(parseFloat(strsalFRRate)<parseFloat(strSalStock[0]))
        {
            //Nathan 8-Jan-2010
            txt_Rate.value=strsalFRRate;
            alert("Sale Rate ("+ txt_Rate.value + " ) Should be > than Cost Price (" + custRound(strSalStock[0],RatePrecision) +" )");
            txt_Rate.value = "";
            txt_Amount.value =parseFloat(txt_Rate.value) * parseFloat(txt_qty.value);
            txt_Amount.value=custRound(txt_Amount.value,RatePrecision);
            if(trimAll(hidreateoverride.value)=="1")
                txt_Rate.disabled=false;
            else
                txt_Rate.disabled=true;
           
            return false;
            
        }

        strSaleRate = (parseFloat(strsalFRRate)/100)*85;
        if(parseFloat(strSaleRate)<parseFloat(strSalStock[0]))
        {
                
            txt_Rate.value = (parseFloat(strsalFRRate)+parseFloat(strSalStock[0]))/2;
            txt_Amount.value =parseFloat(txt_Rate.value) * parseFloat(txt_qty.value);
            txt_Amount.value=custRound(txt_Amount.value,RatePrecision);
            if(trimAll(hidreateoverride.value)=="1")
                txt_Rate.disabled=false;
            else
                txt_Rate.disabled=true;
        }
        else
        txt_Rate.value = strSaleRate;
        
    }    
        
    txt_Rate.value = custRound(txt_Rate.value,RatePrecision);
    txt_Amount.value =parseFloat(txt_Rate.value) * parseFloat(txt_qty.value);
    txt_Amount.value=custRound(txt_Amount.value,RatePrecision);
    
    fnTruncateDecimal(txt_Rate);
    fnreplacezero(txt_Rate);
    fnreplacezero(txt_Amount);
    
    if(fnIsValidNumber(txt_Amount.value)==false)
        txt_Amount.value="";
        
    if(trimAll(hidreateoverride.value)=="1")
        txt_Rate.disabled=false;
    else
        txt_Rate.disabled=true;
    
}

        function fnSelectItem(selIndex)
        {
            var strerrmsg="";
            fnElements();
            fnGetGridElements();
            txt_ChangeIndex.value=selIndex;

            if(selIndex==1)
            {
////                if(trimAll(txt_SupplierID.value)=="")
////                    txt_SupplierID.value="0";

////                if(cboDeliveryTo.value=="1") 
////                    if(trimAll(txt_SupplierID.value)=="0")
////                        strerrmsg+="Supplier Name\n";

////                if(cboDeliveryTo.value=="2") 
////                    if(trimAll(txt_SupplierID.value)=="0")
////                        strerrmsg+="Customer Name\n";

////                if(cboDeliveryTo.value=="3") 
////                    if(trimAll(txt_SupplierID.value)=="0")
////                        strerrmsg+="Executive Name\n";

////                if(cboDeliveryTo.value=="4") 
////                    if(trimAll(txtName.value)=="")
////                        strerrmsg+="Others Name\n";

                if(trimAll(txt_PartNumber.value)=="")
//                    txt_ItemID.value="0";
//                if(trimAll(txt_ItemID.value)=="0")
                    strerrmsg += "Item Name \n";

                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    txt_PartNumber.value="";
                    document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch").focus();
                    return false;
                }
                var Itemcode = new Array();
                var strtxt=txt_PartNumber.value;
                Itemcode = strtxt.split(",");
                if (Itemcode.length > 1)
                    {
                txt_PartNumber.value = Itemcode[0];                            
                var strParam="";
                if (cboType.value != "1")
                    {
                strParam =fnconcat("itemCode" , OleDbTypeVarChar  ,Itemcode[0],1);
                strParam +=fnconcat("CurDate" , OleDbTypeDBDate  ,txtDate.value,1);
                fnCallWS("AdhocStockOutService",strParam,"fn_GetItemData",fn_RetItemDet)
                }
                else
                {
                if ((cboGenINWNo.value != "-1" && cboGenINWNo.value != "") || (cboGenINWNoUpdate.value !="-1" && cboGenINWNoUpdate.value != ""))
                {
                if(cboGenINWNo.value > "0")
                {
                AdhocDCNo = cboGenINWNo.value
                }
                else if(cboGenINWNoUpdate.value > "0")
                {
                AdhocDCNo = cboGenINWNoUpdate.value
                }
                }
                strParam =fnconcat("itemCode" , OleDbTypeVarChar  ,Itemcode[0],1);
                strParam +=fnconcat("DcNo" , OleDbTypeVarChar, cboGenINWNo.value,0);
                fnCallWS("AdhocStockOutService",strParam,"fn_GetDCItemData",fn_DcRetItemDet)
                }
                }
            }
            
            if (selIndex == 2) {
               
                var Itemcode = new Array();
                var strtxt = txt_Item.value;
                Itemcode = strtxt.split(",");
                if (Itemcode.length > 1) {
                    txt_Item.value = Itemcode[0];
                    //                    txtItem.value=Itemcode[0];
                    txt_PartNumber.value = Itemcode[1];
                    txt_PartNumberID.value = document.getElementById(Gridctrlstr + "txt_Item_id").value;
                    var strParam = "";
                    if (cboType.value != "1") {
                        strParam = fnconcat("itemCode", OleDbTypeVarChar, Itemcode[1], 1);
                        strParam += fnconcat("CurDate", OleDbTypeDBDate, txtDate.value, 1);
                        fnCallWS("AdhocStockOutService", strParam, "fn_GetItemData", fn_RetItemDet)
                        //fnCallWS("AdhocStockOutService",strParam,"GetItemData",directresult)
                    }
                    else {
                        if ((cboGenINWNo.value != "-1" && cboGenINWNo.value != "") || (cboGenINWNoUpdate.value != "-1" && cboGenINWNoUpdate.value != "")) {
                            if (cboGenINWNo.value > "0") {
                                AdhocDCNo = cboGenINWNo.value
                            }
                            else if (cboGenINWNoUpdate.value > "0") {
                                AdhocDCNo = cboGenINWNoUpdate.value
                            }
                        }
                        strParam = fnconcat("itemCode", OleDbTypeVarChar, Itemcode[1], 1);
                        strParam += fnconcat("DcNo", OleDbTypeVarChar, cboGenINWNo.value, 0);
                        fnCallWS("AdhocStockOutService", strParam, "fn_GetDCItemData", fn_DcRetItemDet)
                    }
                }
            }
        }
        
        function fn_RetItemDet(result)
        {
            
    fnGetGridElements();
    var stritemdet = result;
    var stritems = stritemdet.split("^");
    ////   var rateover = document.getElementById(pageCtrlStr+"hidreateoverride"); 
    ////   var qtyover =  document.getElementById(pageCtrlStr+"hidqtyoverridable"); 
    if (stritems.length !=0)
    {
    ////    if(rateover.value=="0")
    ////    {       
    ////    txtRate.disabled=true;
    ////    txtRate.className="txtbox_bold";
    ////    } 
    ////    
    ////    if(qtyover.value=="0")
    ////    {       
    ////    strqty.disabled=true;
    ////    strqty.className="txtbox_bold";
    ////    } 
    // 
        hid_RowStatus.value="0";
        txt_Item .value = stritems[0];
        txt_ItemID.value = stritems[1];
        txt_qty .value = stritems[2];
        txt_Rate.value = stritems[3];
        //txtSaleRate=stritems[3];
         
        txt_UOM.value = stritems[4];
        txt_uomid .value = stritems[5];
        txt_UOMScale .value = stritems[6];
        txt_Amount .value="";
        txt_SerialNoType.value=stritems[7];
        txt_SerialNoName.value=stritems[8];
        txt_qty.value=custRound(txt_qty.value,txt_UOMScale.value);
        //txtRate.value=custRound(txtRate.value,RatePrecision);
        //txtAmount.value = parseFloat(txtRate.value) * parseFloat(txt_qty.value) 
        fnreplacezero(txt_qty);
        //fnreplacezero(txtRate);
        fnreplacezero(txt_Amount);
    }
}

function fn_DcRetItemDet(result)
            { 
          
            fnGetGridElements();
            var stritemdet = result;
            var stritems = stritemdet.split("^");
            if (stritems.length !=0)
            {
    ////    if(rateover.value=="0")
    ////    {       
    ////    txtRate.disabled=true;
    ////    txtRate.className="txtbox_bold";
    ////    } 
    ////    
    ////    if(qtyover.value=="0")
    ////    {       
    ////    strqty.disabled=true;
    ////    strqty.className="txtbox_bold";
    ////    } 
    // 
        hid_RowStatus.value="0";
        txt_Item .value = stritems[0];
        txt_ItemID.value = stritems[1];
        txt_qty .value = stritems[2];
        txt_Rate.value = stritems[3];
        //txtSaleRate=stritems[3];
        
        txt_UOM.value = stritems[4];
        txt_uomid .value = stritems[5];
        txt_UOMScale .value = stritems[6];
        txt_Amount .value="";
        txt_SerialNoType.value=stritems[7];
        txt_SerialNoName.value=stritems[8];
        txt_AdhocStockInID .value=stritems[9];
        txt_AdhocStockInDetailID .value=stritems[10]; 
        txt_qty.value=custRound(txt_qty.value,txt_UOMScale.value);
        //txt_DueDate .value = stritems[11];
        txt_AdhocStockOutDetailID .value= stritems[12];
        txt_Packing .value =stritems[13];
        txt_Rate.value=custRound(txt_Rate.value,RatePrecision);
        txt_Amount.value = parseFloat(txt_Rate.value) * parseFloat(txt_qty.value) 
//        fnreplacezero(txt_qty);
//       fnreplacezero(txt_Rate);
//        fnreplacezero(txt_Amount);
    }
}


        function fnTruncateDecimal(textbox)
        {
            if (textbox.value!="")
            {
                var fx = parseFloat(textbox.value)
                textbox.value= fx.toFixed(2);
            }
            else
            {
                textbox.value="0.00"
            }
        }  

        function fnreplacezero(textbox)   
        {
            if ( parseFloat(textbox.value)==0)
                textbox.value=""
        }

        function directresult(result)
        {
            fnGetGridElements();
            var stritemdet = result;
            var stritems = stritemdet.split("^");

            if (stritems.length !=0)
            {
                fnTruncateDecimal(txt_Rate);
                txt_Item.value = stritems[0];
                txt_ItemID.value = stritems[1];
////                txt_Rate.value = stritems[2];
                txt_UOM.value = stritems[3];
                txt_uomid.value = stritems[4];
                txt_UOMScale.value = stritems[5];
                txt_SerialNoType.value=stritems[6];
                txt_SerialNoName.value=stritems[7];

                fnTruncateDecimal(txt_Rate);
                fnreplacezero(txt_Rate);
            }
        }

        function fnclearCtrl()
        {
            txt_PartNumber.value="";
            txt_PartNumberID.value="";
            txt_Item.value="";
            txt_ItemID.value="0";
            txt_Rate.value="";
            txt_qty.value="";
            txt_UOM.value="";
            txt_uomid.value="0";
            txt_Amount.value="";
            txt_UOMScale.value="0";
            txt_DueDate.value="";
            txt_AdhocStockInID.value="0";
            txt_AdhocStockInDetailID.value="0";
            txt_AdhocStockOutDetailID.value="0";
            txt_ItemDescription.value="";
        }

        function fnvalidatepartnumber(index)
        {
      
          fnElements();
            var strerrmsg="";
           
               if (index == 1)
                {
               if(trimAll(txt_SupplierID.value)=="")
                    txt_SupplierID.value="0";

                if(cboDeliveryTo.value=="1") 
                    if(trimAll(txt_SupplierID.value)=="0")
                        strerrmsg+="Supplier Name\n";

                if(cboDeliveryTo.value=="2") 
                    if(trimAll(txt_SupplierID.value)=="0")
                        strerrmsg+="Customer Name\n";

                if(cboDeliveryTo.value=="3") 
                    if(trimAll(txt_SupplierID.value)=="0")
                        strerrmsg+="Executive Name\n";

                if(cboDeliveryTo.value=="4") 
                    if(trimAll(txtName.value)=="")
                        strerrmsg+="Others Name\n";
             
                if(cboType.value=="-1") 
                    strerrmsg+="Type \n";
                
                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    cboType.focus();
                    return false;
                }
                else
                 if(cboType.value=="-1")
                {
                cbtype = 0
                }
                else
                {
                cbtype = cboType.value
                }
//                if (cboGenINWNo.value != "-1" && cboGenINWNo.value != "")
//                {
//                AdhocDCNo = cboGenINWNo.value
//                }
                if ((cboGenINWNo.value != "-1" && cboGenINWNo.value != "") || (cboGenINWNoUpdate.value !="-1" && cboGenINWNoUpdate.value != ""))
                {
                if(cboGenINWNo.value > "0")
                {
                AdhocDCNo = cboGenINWNo.value
                }
                else if(cboGenINWNoUpdate.value > "0")
                {
                AdhocDCNo = cboGenINWNoUpdate.value
                }
                }
                else
                {
                AdhocDCNo = 0
                }
                 txt_Param = document.getElementById(Gridctrlstr + "txt_PartNumber_webfnparam");
                 txt_Param.value = "," + cbtype +"," + AdhocDCNo;
                    return true;
                }
                    if (index == 2)
                {
               if(trimAll(txt_SupplierID.value)=="")
                    txt_SupplierID.value="0";

                if(cboDeliveryTo.value=="1") 
                    if(trimAll(txt_SupplierID.value)=="0")
                        strerrmsg+="Supplier Name\n";

                if(cboDeliveryTo.value=="2") 
                    if(trimAll(txt_SupplierID.value)=="0")
                        strerrmsg+="Customer Name\n";

                if(cboDeliveryTo.value=="3") 
                    if(trimAll(txt_SupplierID.value)=="0")
                        strerrmsg+="Executive Name\n";

                if(cboDeliveryTo.value=="4") 
                    if(trimAll(txtName.value)=="")
                        strerrmsg+="Others Name\n";
             
                if(cboType.value=="-1") 
                    strerrmsg+="Type \n";
                
                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    cboType.focus();
                    return false;
                }
                else
                 if(cboType.value=="-1")
                {
                cbtype = 0
                }
                else
                {
                cbtype = cboType.value
                }
//                if (cboGenINWNo.value != "-1" && cboGenINWNo.value != "")
//                {
//                AdhocDCNo = cboGenINWNo.value
//                }
                if ((cboGenINWNo.value != "-1" && cboGenINWNo.value != "") || (cboGenINWNoUpdate.value !="-1" && cboGenINWNoUpdate.value != ""))
                {
                if(cboGenINWNo.value > "0")
                {
                AdhocDCNo = cboGenINWNo.value
                }
                else if(cboGenINWNoUpdate.value > "0")
                {
                AdhocDCNo = cboGenINWNoUpdate.value
                }
                }
                else
                {
                AdhocDCNo = 0
                }
                 txt_Param = document.getElementById(Gridctrlstr + "txt_Item_webfnparam");
                 txt_Param.value = "," + cbtype +"," + AdhocDCNo ;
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
}

function fnSerialnoPopup()
        {
    
    fnGetGridElements();
    fnElements();
//    fnvalidatepartnumberCHK();
    var strerrmsg = "";
       
    
    if(trimAll(txt_Packing.value)=="0")
        txt_Packing.value="";
        
    if(trimAll(txt_qty .value)=="0")
        txt_qty.value="";
        
    if(trimAll(txt_qty.value)=="")
        strerrmsg+="Quantity \n"; 
    
//    if(trimAll(txt_Packing.value)=="")
//       strerrmsg+="Packing \n";                    
  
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
        //txt_AdhocStockInID.value="";
        hidAdhocStkOutPack.value="";
        HidItemID.value="";
        HidStkInBDetailID.value="";
        HidAdSIQty.value= txt_qty .value;
        hidAdhocStkOutPack.value=txt_Packing.value;
        HidItemID.value=txt_ItemID.value;
//        HidStkInBDetailID.value=txt_RQDetailId.value;
        HidSNoType.value=txt_SerialNoType.value;
        HidSerialType.value=txt_SerialNoType.value;
        // if(hid_RowStatus.value!="1")
        //{
        //window.showModalDialog("../General/SnoFileUploader.aspx?SessNam=SessAdhocStkOutSerialNoAry","#1","dialogHeight:200px; dialogWidth:300px;"+"edge: Raised; center: Yes;" + "help: No; resizable: Yes; status: No;");
        //}  
        postBackHiddenField(ctrlBasestr+"HidSerialNo");
        return true;
    }
}
     
function fnSnoAddClear()
{
    lblQtyErrMsg=document.getElementById(ctrlBasestr+"lblQtyErrMsg");        
    lblQtyErrMsg.value ="";
    pnlSerialNo=document.getElementById(ctrlBasestr+"pnlSerialNo");
    pnlSerialNo.style.display="none";
    postBackHiddenField(ctrlBasestr+"hidSerialSessClear");
    postBackHiddenField(ctrlBasestr+"HidSNoSessionClear");
}

function fnSnoAdd()
{  
    fnGetGridElements();
    var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
    var strerrmsg="";
    var txtSerialNoQty="0.00";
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

        if((trimAll(UsrCtrlSerialNoID.value)=="") || (trimAll(UsrCtrlSerialNoID.value)=="0"))
        strerrmsg= strerrmsg + "Valid SerialNo (or) SerialNo should not be Empty \n";

        if(parseInt(UsrCtrlSerialNoID.value)>=1)
            if(trimAll(txt_SnoQty.value)=="")
                strerrmsg= strerrmsg + txtSerialNo.value + " - Quantity should not be Empty \n";

        if(parseInt(UsrCtrlSerialNoID.value)>=1)
            if(txt_SerialNoType.value=="3")
            {
                if(trimAll(txt_SnoHidQuantity.value)!="" && trimAll(txt_SnoQty.value)!="")
                {
                    if(parseFloat(txt_SnoQty.value)>parseFloat(txt_SnoHidQuantity.value))
                        strerrmsg= strerrmsg + txtSerialNo.value+ " - Quantity should be Less then Batch Quantity ("+txt_SnoHidQuantity.value+ ")\n";
                }
            }

    }

    if (strerrmsg != "")
    {
        HidSerialFlag.value="";
        alert("Enter Valid Data for \n"+ strerrmsg);
        UsrCtrlSerialNo=UsrCtrlSerialNo.value;
        UsrCtrlSerialNoID=UsrCtrlSerialNoID.value;        
        postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd");
        return false;
    }

    txt_qty.value = txtSerialNoQty;
    txt_Packing.value = grdSerialNo.rows.length -1
    hidAdhocStkOutPack.value=grdSerialNo.rows.length -1; 
    fnChange(3);
    HidSerialFlag.value="1";
    postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd"); 
}


function fnSeSNoItemValidation()
{
        fnGetGridElements();
    var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
    for(inti=0;inti<=grdSerialNo.rows.length;inti++)
    {
        
        if((inti + 2) < 10)
            strPrefix = "grdSerialNo_ctl0";
        else
            strPrefix="grdSerialNo_ctl";
        document.getElementById(Gridctrlstr+"txt_SONO_id")
        
        txtParam=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_webfnparam");
        txtParam.value =","+txt_ItemID.value + "," + txt_SerialNoType.value + "," + cboStockpoint.value + "," + chkShowAllBatch.checked;//+ "," + txt_RQDetailId.value;
    }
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
        txt_qty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtQuantity");
        txtEHSerialID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtEHSerialID");
        var strQtySplit=UsrCtrlSerialNoID.value;
        
        if(strQtySplit!="")
        {
            var strQty=strQtySplit.split(":");
            
            if(fnIsValidNumber(strQty[1])==true)
            {
            txtEHSerialID.value=strQty[0];
            txt_qty.value=strQty[1];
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
        txtSerialNo.value=UsrCtrlSerialNo.value;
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
    txt_qty.value=HidAllowedSNQty.value;
}