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
    var txt_AdhocStockOutID;
    var txt_AdhocStockOutDetailID;
    var txt_AdhocStockInDetailID;
    var txt_DelFlg;
    var txt_ItemDescription;
    
    var txt_Packing;
    var txt_SerialNoType;
    var HidSerialFlag;
    var HidAllowedSNQty;
    var hidAdhocStkInPack;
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
                txt_AdhocStockOutID = document.getElementById(Gridctrlstr + "txt_AdhocStockOutID");
                txt_AdhocStockOutDetailID = document.getElementById(Gridctrlstr + "txt_AdhocStockOutDetailID");
                txt_AdhocStockInDetailID = document.getElementById(Gridctrlstr + "txt_AdhocStockINDetailID");
                txt_DelFlg = document.getElementById(Gridctrlstr + "txt_DelFlg");
                txt_ChangeIndex=document.getElementById(ctrlSecondstr+"txtChangeIndex");
                
                txt_Packing = document.getElementById(Gridctrlstr + "txt_Packing");
                txt_SerialNoType = document.getElementById(Gridctrlstr + "txt_SerialNoType");

                HidSerialFlag=document.getElementById(ctrlBasestr+ "HidSerialFlag");
                HidAllowedSNQty=document.getElementById(ctrlBasestr+"HidAllowedSNQty");
                hidAdhocStkInPack=document.getElementById(ctrlBasestr+"hidAdhocStkInPack");
                hid_RowEdit=document.getElementById(ctrlBasestr+"hid_RowEdit");
                hidShowAllItems=document.getElementById(ctrlBasestr+"hidShowAllItems");
                HidItemID=document.getElementById(ctrlBasestr+"HidItemID");
                HidStkInBDetailID=document.getElementById(ctrlBasestr+"HidStkInBDetailID");
                HidSNoType=document.getElementById(ctrlBasestr+"HidSNoType");
                HidSerialType = document.getElementById(ctrlBasestr + "HidSerialType");
                HidAdSIQty=document.getElementById(ctrlBasestr+"HidAdSIQty");
                chkShowAllBatch=document.getElementById(ctrlBasestr+"chkShowAllBatch");
                grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
                txt_SerialNoName = document.getElementById(Gridctrlstr + "txt_SerialNoName");
                hid_RowStatus=document.getElementById(ctrlBasestr+ "hid_RowStatus"); 
                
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
                if(cboReceivedFrom.value=="1") 
                    if(trimAll(txt_SupplierID.value)=="0")
                        strerrmsg+="Supplier Name\n";
                if(cboReceivedFrom.value=="2") 
                    if(trimAll(txt_SupplierID.value)=="0")
                        strerrmsg+="Customer Name\n";
                if(cboReceivedFrom.value=="3") 
                    if(trimAll(txt_SupplierID.value)=="0")
                        strerrmsg+="Executive Name\n";
                if(cboReceivedFrom.value=="4") 
                    if(trimAll(txtName.value)=="")
                        strerrmsg+="Others Name\n";
                if(trimAll(txt_PartNumberID.value)=="")
                    strerrmsg+="Part Number \n";
                    
                    if(txt_Packing.value=="")
                    txt_Packing.value="0";
                    
                     var tr = txt_ItemDescription.value.length
            if (tr > 2000)
                strerrmsg += "Description length with in 2000 Characters \n";
                
                if(trimAll(txt_Rate.value)=="")
                    txt_Rate.value="0.00"
                if(trimAll(txt_Rate.value)=="0.00")
                    strerrmsg+="Rate Should be Greater than 0 \n";
                if(trimAll(txt_qty.value)=="")
                    txt_qty.value="0"
                if(trimAll(txt_qty.value)=="0")
                    strerrmsg+="Qty Should be Greater than 0 \n";
                if(trimAll(cboType.value)==2)
                { 
                    if(trimAll(txt_DueDate.value)=="") 
                        strerrmsg+="Due Date\n";
                    if(trimAll(txt_DueDate.value)!="") 
                    {
                        var retval=validateDateddMMMyyyy(trimAll(txt_DueDate.value));
                        if(retval==false) 
                            strerrmsg+="Due Date format DD-MMM-YYYY(01-Jan-2008)\n";
                    }
                    if(trimAll(txtDate.value)!="" && trimAll(txt_DueDate.value)!="" ) 
                        if(fnCompareDt(txtDate.value,txt_DueDate.value)==1)
                            strerrmsg+="Ad-hoc Stock IN DueDate should be Greater than or Equal to Current Date\n";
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
     
           if(cboType.value !="1")
           {
            if(trimAll(UsrCtrlSerialNoID.value)=="" || trimAll(txtSerialNo.value)=="")
                    strerrmsg+= "SerialNo should not be Empty \n";
           }    
             if(cboType.value =="1")
           {
            if(trimAll(UsrCtrlSerialNoID.value)=="" || trimAll(txtSerialNo.value)=="")
                    strerrmsg+= "SerialNo should not be Empty \n";
           }         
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
        
            function fnChange(flag)
            {
           
                var strerrmsg="";
                fnGetGridElements();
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
                        fnreplacezero(txt_qty);
                        fnreplacezero(txt_Amount);
                        if(fnIsValidNumber(txt_Amount.value)==false)
                            txt_Amount.value="";
                        alert("Enter Valid Data for.\n" +strerrmsg);
                        return false;
                    }
                    if(strerrmsg=="")
                    {
                        txt_Rate.value=custRound(txt_Rate.value,RatePrecision);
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
                        txt_qty.value=custRound(txt_qty.value,txt_UOMScale.value);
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
            }
        
     
            function fnSelectItem(selIndex) {

                var strerrmsg = "";
                fnElements();
                fnGetGridElements();
                txt_ChangeIndex.value = selIndex;

                if (selIndex == 1) {

                    if (trimAll(txt_SupplierID.value) == "")
                        txt_SupplierID.value = "0";

                    if (cboReceivedFrom.value == "1")
                        if (trimAll(txt_SupplierID.value) == "0")
                            strerrmsg += "Supplier Name\n";

                    if (cboReceivedFrom.value == "2")
                        if (trimAll(txt_SupplierID.value) == "0")
                            strerrmsg += "Customer Name\n";

                    if (cboReceivedFrom.value == "3")
                        if (trimAll(txt_SupplierID.value) == "0")
                            strerrmsg += "Executive Name\n";

                    if (cboReceivedFrom.value == "4")
                        if (trimAll(txtName.value) == "")
                            strerrmsg += "Others Name\n";

                    if (trimAll(txt_PartNumber.value) == "")
                        strerrmsg += "Ledger Name \n";

                    if (strerrmsg != "") {
                        alert("Enter Valid Data for.\n" + strerrmsg);
                        txt_PartNumber.value = "";
                        return false;
                    }

                    var Itemcode = new Array();
                    var strtxt = txt_PartNumber.value;
                    Itemcode = strtxt.split(",");
                    if (Itemcode.length > 1) {
                        txt_PartNumber.value = Itemcode[0];

                        var strParam = "";
                        if (cboType.value != "1") {
                            strParam = fnconcat("itemCode", OleDbTypeVarChar, Itemcode[0], 1);
                            strParam += fnconcat("CurDate", OleDbTypeDBDate, txtDate.value, 1);
                            fnCallWS("AdhocStockINService", strParam, "fn_GetItemData", fn_RetItemDet)
                        }
                        else {
                            if ((cboAdhocDCNo.value != "-1" && cboAdhocDCNo.value != "") || (cboAdhocDCNoUpdate.value != "-1" && cboAdhocDCNoUpdate.value != "")) {
                                if (cboAdhocDCNo.value > "0") {
                                    AdhocDCNo = cboAdhocDCNo.value
                                }
                                else if (cboAdhocDCNoUpdate.value > "0") {
                                    AdhocDCNo = cboAdhocDCNoUpdate.value
                                }
                            }
                            strParam = fnconcat("itemCode", OleDbTypeVarChar, Itemcode[0], 1);
                            strParam += fnconcat("DcNo", OleDbTypeVarChar, AdhocDCNo, 0);
                            fnCallWS("AdhocStockINService", strParam, "fn_GetDCItemData", fn_DcRetItemDet)
                        }
                    }
                }

                if (selIndex == 2) {

                    var Itemcode = new Array();
                    var strtxt = txt_Item.value;
                    Itemcode = strtxt.split(",");
                    txt_Item.value = Itemcode[0];
                    //                    txtItem.value=Itemcode[0];
                    if (Itemcode.length > 1) {
                        txt_PartNumber.value = Itemcode[1];
                        txt_PartNumberID.value = document.getElementById(Gridctrlstr + "txt_Item_id").value;
                        var strParam = "";
                        if (cboType.value != "1") {
                            strParam = fnconcat("itemCode", OleDbTypeVarChar, Itemcode[1], 1);
                            strParam += fnconcat("CurDate", OleDbTypeDBDate, txtDate.value, 1);
                            //fnCallWS("AdhocStockINService",strParam,"GetItemData",fndirectresult)
                            fnCallWS("AdhocStockINService", strParam, "fn_GetItemData", fn_RetItemDet)
                        }
                        else {
                            if ((cboAdhocDCNo.value != "-1" && cboAdhocDCNo.value != "") || (cboAdhocDCNoUpdate.value != "-1" && cboAdhocDCNoUpdate.value != "")) {
                                if (cboAdhocDCNo.value > "0") {
                                    AdhocDCNo = cboAdhocDCNo.value
                                }
                                else if (cboAdhocDCNoUpdate.value > "0") {
                                    AdhocDCNo = cboAdhocDCNoUpdate.value
                                }
                            }
                            strParam = fnconcat("itemCode", OleDbTypeVarChar, Itemcode[1], 1);
                            strParam += fnconcat("DcNo", OleDbTypeVarChar, AdhocDCNo, 0);
                            fnCallWS("AdhocStockINService", strParam, "fn_GetDCItemData", fn_DcRetItemDet)
                        }
                    }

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
            
           function fn_RetItemDet(result)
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
        txt_AdhocStockOutID.value=stritems[9];
        txt_AdhocStockOutDetailID.value=stritems[10]; 
        txt_qty.value=custRound(txt_qty.value,txt_UOMScale.value);
        //txt_DueDate .value = stritems[11];
         txt_Packing .value=stritems[12];
        txt_Rate.value=custRound(txt_Rate.value,RatePrecision);
        txt_Amount.value = parseFloat(txt_Rate.value) * parseFloat(txt_qty.value) 
        fnreplacezero(txt_qty);
        fnreplacezero(txt_Rate);
        fnreplacezero(txt_Amount);
    }
}

            function fnreplacezero(textbox)   
            {
                if ( parseFloat(textbox.value)==0)
                    textbox.value=""
            }

            function fndirectresult(result)
            {

                fnGetGridElements();
                var stritemdet = result;
                var stritems = stritemdet.split("^");

                if (stritems.length !=0)
                {
                    fnTruncateDecimal(txt_Rate);

                    txt_Item.value = stritems[0];
                    txt_ItemID.value = stritems[1];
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
                txt_AdhocStockOutID.value="0";
                txt_AdhocStockOutDetailID.value="0";
                txt_AdhocStockInDetailID.value="0";
            }

            function fnvalidatepartnumber(index)
            {
           
                fnElements();
                fnGetGridElements();
                var strerrmsg="";
                
                if (index == 1)
                {
                if(cboType.value=="-1") 
                    strerrmsg+="Type \n";
                
                if(strerrmsg!="")
                {
                    cboType.focus();
                    alert("Enter Valid Data for.\n" +strerrmsg);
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
//                if (cboAdhocDCNo.value != "-1" && cboAdhocDCNo.value != "")
//                {
//                AdhocDCNo = cboAdhocDCNo.value
//                }
                if ((cboAdhocDCNo.value != "-1" && cboAdhocDCNo.value != "") || (cboAdhocDCNoUpdate.value !="-1" && cboAdhocDCNoUpdate.value !=""))
                {
                if(cboAdhocDCNo.value > "0")
                {
                AdhocDCNo = cboAdhocDCNo.value
                }
                else if(cboAdhocDCNoUpdate.value > "0")
                {
                AdhocDCNo = cboAdhocDCNoUpdate.value
                }
                }
                else
                {
                AdhocDCNo = 0
                }
                 txt_Param = document.getElementById(Gridctrlstr + "txt_PartNumber_webfnparam");
                 txt_Param.value = "," + cbtype +"," + AdhocDCNo ;
                    return true;
                    }
                    
                    if (index == 2)
                {
                if(cboType.value=="-1") 
                    strerrmsg+="Type \n";
                
                if(strerrmsg!="")
                {
                    cboType.focus();
                    alert("Enter Valid Data for.\n" +strerrmsg);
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
//                if (cboAdhocDCNo.value != "-1" && cboAdhocDCNo.value != "")
//                {
//                AdhocDCNo = cboAdhocDCNo.value
//                }
                if ((cboAdhocDCNo.value != "-1" && cboAdhocDCNo.value != "") || (cboAdhocDCNoUpdate.value !="-1" && cboAdhocDCNoUpdate.value !=""))
                {
                if(cboAdhocDCNo.value > "0")
                {
                AdhocDCNo = cboAdhocDCNo.value
                }
                else if(cboAdhocDCNoUpdate.value > "0")
                {
                AdhocDCNo = cboAdhocDCNoUpdate.value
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
        //txt_AdhocStockOutID.value="";
        hidAdhocStkInPack.value="";
        HidItemID.value="";
        HidStkInBDetailID.value="";
        HidAdSIQty.value= txt_qty .value;
        hidAdhocStkInPack.value=txt_Packing.value;
        HidItemID.value=txt_ItemID.value;
//        HidStkInBDetailID.value=txt_RQDetailId.value;
        HidSNoType.value=txt_SerialNoType.value;
        HidSerialType.value=txt_SerialNoType.value;
        // if(hid_RowStatus.value!="1")
        //{
        //window.showModalDialog("../General/SnoFileUploader.aspx?SessNam=SessAdhocStkInSerialNoAry","#1","dialogHeight:200px; dialogWidth:300px;"+"edge: Raised; center: Yes;" + "help: No; resizable: Yes; status: No;");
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
    fnElements();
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
        
        if (cboType.value != "1")
        {
        if (UsrCtrlSerialNoID.value=="")
        {
        UsrCtrlSerialNoID.value="0"
        }
        if((trimAll(UsrCtrlSerialNoID.value)=="") || (trimAll(UsrCtrlSerialNo.value)==""))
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
            if (cboType.value == "1")
            {
             if (UsrCtrlSerialNoID.value=="")
        {
        UsrCtrlSerialNoID.value="0"
        }
            if((trimAll(UsrCtrlSerialNoID.value)=="") || (trimAll(UsrCtrlSerialNo.value)=="")) 
        strerrmsg= strerrmsg + "Valid SerialNo (or) SerialNo should not be Empty \n";

        if(parseInt(UsrCtrlSerialNoID.value)>=0)
            if(trimAll(txt_SnoQty.value)=="")
                strerrmsg= strerrmsg + txtSerialNo.value + " - Quantity should not be Empty \n";

        if(parseInt(UsrCtrlSerialNoID.value)>=0)
            if(txt_SerialNoType.value=="3")
            {
                if(trimAll(txt_SnoHidQuantity.value)!="" && trimAll(txt_SnoQty.value)!="")
                {
                    if(parseFloat(txt_SnoQty.value)>parseFloat(txt_SnoHidQuantity.value))
                        strerrmsg= strerrmsg + txtSerialNo.value+ " - Quantity should be Less then Batch Quantity ("+txt_SnoHidQuantity.value+ ")\n";
                }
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
    hidAdhocStkInPack.value=grdSerialNo.rows.length -1; 
    fnChange(1);
    HidSerialFlag.value="1";
    postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd"); 
}


function fnSeSNoItemValidation()
{
   fnElements();
   fnGetGridElements();
   if(cboType.value != "1")
   {
   var AdhocDCNo = 0
    var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
    for(inti=0;inti<=grdSerialNo.rows.length;inti++)
    {
        
        if((inti + 2) < 10)
            strPrefix = "grdSerialNo_ctl0";
        else
            strPrefix="grdSerialNo_ctl";
        document.getElementById(Gridctrlstr+"txt_SONO_id")
        
        txtParam=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_webfnparam");
        txtParam.value =","+txt_ItemID.value + "," + txt_SerialNoType.value + "," + cboStockpoint.value + "," + chkShowAllBatch.checked + "," + AdhocDCNo;//+ "," + txt_RQDetailId.value;
    }
    }
    
   if(cboType.value == "1")
   {
   var AdhocDCNoUpdate;
   if (cboAdhocDCNo.value !="")
   {
   AdhocDCNoUpdate = cboAdhocDCNo.value;
   }
   else
   {
   AdhocDCNoUpdate = cboAdhocDCNoUpdate.value;
   }
    var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
    for(inti=0;inti<=grdSerialNo.rows.length;inti++)
    {
        
        if((inti + 2) < 10)
            strPrefix = "grdSerialNo_ctl0";
        else
            strPrefix="grdSerialNo_ctl";
        document.getElementById(Gridctrlstr+"txt_SONO_id")
        
        txtParam=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_webfnparam");
        txtParam.value =","+txt_ItemID.value + "," + txt_SerialNoType.value + "," + cboStockpoint.value + "," + chkShowAllBatch.checked + "," + AdhocDCNoUpdate;//+ "," + txt_RQDetailId.value;
    }
    }
}
    
function fnSerialNoselected()
{
    fnElements();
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
        
         if(cboType.value == "1")
        {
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
    else{
      if(strQtySplit!="")
        {
            var strQty=strQtySplit.split(":");
            
            if(fnIsValidNumber(strQty[1])==true)
            {
            txtEHSerialID.value=strQty[0];
            txt_qty.value=strQty[1];
            }
        }
         if(parseInt(txtEHSerialID.value)>=0)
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
}
    
function fnSerialNochange()
{
 fnElements();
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
        
//        if(cboType.value == "1")
//        {
//        var strQtySplit=UsrCtrlSerialNoID.value;
//        
//        if(strQtySplit!="")
//        {
//            var strQty=strQtySplit.split(":");
//            
//            if(fnIsValidNumber(strQty[1])==true)
//            {
           if (txtEHSerialID =="")
           {
            txtEHSerialID.value="0";
            }
            //txt_qty.value=strQty[1];
//            }
//        }
         if(parseInt(txtEHSerialID.value)>=0)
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
//    }
    }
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
            
            
            
            
