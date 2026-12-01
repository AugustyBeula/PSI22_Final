// JScript File

  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_" ;
  var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
  var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     
  var txtPartnumber;
  var txtitem;
  var txtitem_id;
  var txtItemId;
  var txtQty;
  var txtRate;
  var lblMsg;
  var txt_ChangeIndex;
  var btnitem;
  var txtUOMScale;     
  var txtAmount;
  var txtuom;
  var txtuomid;
  var txtPartnumberid;
  var txtSaleRate;
  var stritemdet;
  var txt_SaleRate;
  var strSalStock;
  var strsalFRRate;
  
  var txt_RQNo;
  var txt_RQNoid;
  var txt_RQID;
  var ddRQItem;
  var ddRQItemid;
  var RQDetailid;
  var hidAdhocStkOutBranch;

  var txt_Packing;
  var txt_SerialNoType;
  var HidSerialFlag;
  var HidAllowedSNQty;
  var hidStkOutBPack;
  var hid_RowEdit;
  var hidShowAllItems;
  var HidItemID;
  var HidStkInBDetailID;
  var HidSNoType;
  var HidSerialType;
  var HidSIBQty;
  var chkShowAllBatch;
  var grdSerialNo;
  var txt_SerialNoName;
  var HidPartNumber;
  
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

function fnGetGridElements()
    {
   
    txt_RQNo = document.getElementById(Gridctrlstr + "txt_RQNo_txtsearch");
    txt_RQNoid=document.getElementById(Gridctrlstr+"txt_RQNo_id");
    txt_RQID = document.getElementById(Gridctrlstr + "txt_RQID");
    ddRQItem = document.getElementById(Gridctrlstr + "dd_RQItem_RQDetailId_txtsearch");
    ddRQItemid = document.getElementById(Gridctrlstr + "dd_RQItem_RQDetailId_id");
    RQDetailid = document.getElementById(Gridctrlstr + "txt_RQDetailId");
 
    txtPartnumber = document.getElementById(Gridctrlstr + "txt_PartNumber_txtsearch");
    txtPartnumberid = document.getElementById(Gridctrlstr + "txt_PartNumber_id");
    txtitem = document.getElementById(Gridctrlstr + "txt_Item_txtsearch");
    txtitem_id = document.getElementById(Gridctrlstr + "txt_Item_id");
    txtItemId = document.getElementById(Gridctrlstr + "txt_Itemid");
    txtQty = document.getElementById(Gridctrlstr + "txt_Qty");
    txtRate = document.getElementById(Gridctrlstr + "txt_Rate");
    txtuom = document.getElementById(Gridctrlstr + "txt_uom");
    txtuomid = document.getElementById(Gridctrlstr + "txt_uomid");
    
    txtUOMScale = document.getElementById(Gridctrlstr + "txt_UOMScale");
    txtAmount = document.getElementById(Gridctrlstr + "txt_Amount");
    btnitem=document.getElementById(Gridctrlstr+"btn_item");
    txt_ChangeIndex=document.getElementById(ctrlSecondstr+"txtChangeIndex");
    txt_SaleRate=document.getElementById(Gridctrlstr+"txt_SalRate");
    hidAdhocStkOutBranch = document.getElementById(ctrlBasestr + "hidAdhocStkOutBranch");

    txt_Packing = document.getElementById(Gridctrlstr + "txt_Packing");
    txt_SerialNoType = document.getElementById(Gridctrlstr + "txt_SerialNoType");
    HidSerialFlag = document.getElementById(ctrlBasestr + "HidSerialFlag");
    HidAllowedSNQty = document.getElementById(ctrlBasestr + "HidAllowedSNQty");
    hidStkOutBPack = document.getElementById(ctrlBasestr + "hidStkOutBPack");
    hid_RowEdit = document.getElementById(ctrlBasestr + "hid_RowEdit");
    hidShowAllItems = document.getElementById(ctrlBasestr + "hidShowAllItems");
    HidItemID = document.getElementById(ctrlBasestr + "HidItemID");
    HidPartNumber=document.getElementById(ctrlBasestr + "HidPartNumber");
    HidStkInBDetailID = document.getElementById(ctrlBasestr + "HidStkInBDetailID");
    HidSNoType = document.getElementById(ctrlBasestr + "HidSNoType");
    HidSerialType = document.getElementById(ctrlBasestr + "HidSerialType");
    HidSIBQty = document.getElementById(ctrlBasestr + "HidSIBQty");
    chkShowAllBatch = document.getElementById(ctrlBasestr + "chkShowAllBatch");
    grdSerialNo = document.getElementById(ctrlBasestr + "grdSerialNo");
    txt_SerialNoName = document.getElementById(Gridctrlstr + "txt_SerialNoName");
    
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
       
}
          
 
function fnGridValidate()
{
   
    var strerrmsg="";
    fnElements();
    fnGetGridElements();
    fnGridBtnCtrl(false, ctrlstr);
    
    var txtSerialNoQty = "0.00";
    
    if (cbo_Against.value == "2")
    {
        if(trimAll(txt_RQNoid.value)=="") 
            strerrmsg+="StockRequest NO\n";

        if(trimAll(ddRQItemid.value)=="")
            strerrmsg+="Part Number\n";
         
       if(trimAll(txtitem_id.value)=="")
            strerrmsg+="Item Name\n";
    }
    else
    {
        if(trimAll(txtPartnumber.value)=="") 
            strerrmsg+="Part Number\n";

        if(trimAll(txtPartnumber.value)!="")    
        if(trimAll(txtPartnumberid.value)=="")
            strerrmsg+="Part Number\n";
            
        
    }   


    if(trimAll(txtitem.value)=="")
        strerrmsg+="Item Name\n"; 
                      
    if(trimAll(txtRate.value)=="")
        txtRate.value="0";

    //if(trimAll(txtPartnumberid.value)!="")
    //if(trimAll(txt_SaleRate.value)<=0)
    //{
    //    txtRate.disabled=true;
    //    strerrmsg+="Sale Rate is not fixed for this Item\n";
    //}

    if(parseFloat(txtRate.value)==0) 
        strerrmsg+="Rate must be greater than zero\n";   

    if(trimAll(txtQty.value)=="") 
        txtQty.value="0";

    if(parseFloat(txtQty.value)==0) 
        strerrmsg+="Qty must be greater than zero\n";                        

    fnreplacezero(txtQty);
    //fnreplacezero(txtRate);

    if(trimAll(txtAmount.value)=="")
        txtAmount.value="0";

    //                    if (cbo_Against.value == "1")
    //                    {    
    //                    if(parseFloat(txtRate.value)>0)
    //                    if(parseFloat(txtRate.value)<parseFloat(strSalStock[0]))
    //                        strerrmsg+=("Sale Rate ("+ txtRate.value + " ) Should be => than Cost Price (" + custRound(strSalStock[0],RatePrecision) +" )");
    //                        
    //                    if(parseFloat(txtQty.value)>0)
    //                    if(parseFloat(txtQty.value)>parseFloat(strSalStock[1]))
    //                       strerrmsg+=("Qty ("+ txtQty.value + " ) Should be <= Stock Qty (" + custRound(strSalStock[1],txtUOMScale.value) +" )");
    //                    }

    if ((grdSerialNo != null) && (txt_SerialNoType.value != "0")) {

        if (parseFloat(txtQty.value) != parseFloat(HidAllowedSNQty.value)) {
            strerrmsg += "Qty must be match with SerialNo Qty\n";
        }

        for (inti = 0; inti <= grdSerialNo.rows.length - 2; inti++) {
            if ((inti + 2) < 10)
                strPrefix = "grdSerialNo_ctl0";
            else
                strPrefix = "grdSerialNo_ctl";

            txtSerialNo = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_txtSerialNo");
            txt_SnoQty = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_txtQuantity");
            UsrCtrlSerialNo = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_UsrCtrlSerialNo_txtsearch");
            UsrCtrlSerialNoID = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_UsrCtrlSerialNo_id");
            txtSerialNoQty = parseFloat(txtSerialNoQty) + parseFloat(txt_SnoQty.value);

            if (trimAll(UsrCtrlSerialNoID.value) == "" || trimAll(txtSerialNo.value) == "")
                strerrmsg += "SerialNo should not be Empty \n";

            if (trimAll(txt_SnoQty.value) == "")
                strerrmsg += "Quantity should not be Empty \n";

            if (strerrmsg != "") {

                alert("Enter Valid Data for \n" + strerrmsg);
                fnGridBtnCtrl(true, ctrlstr);
                //            postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd");
                return false;
            }
        }

    }

    if (trimAll(txt_SerialNoType.value) != "0") {
        if (parseFloat(txtQty.value) != parseFloat(HidAllowedSNQty.value))
            strerrmsg += "Qty must be match with SerialNo Qty\n";

//        if (trimAll(txt_SerialNoType.value) == "2") {
            if (parseFloat(txt_Packing.value) != parseFloat(hidStkOutBPack.value))
                strerrmsg += "Pkg must be match with SerialNo Pkg\n";
//        }
    }

    if(strerrmsg!="")
    {
        fnreplacezero(txtRate);
        fnreplacezero(txtAmount);
        alert("Enter Valid Data for.\n" +strerrmsg);
        fnGridBtnCtrl(true, ctrlstr);
        return false;
    }
    else
    {
        //fnTruncateDecimal(txtRate);
        fnTruncateDecimal(txtQty);
        txtQty.value=custRound(txtQty.value,txtUOMScale.value);
        //txtRate.value=custRound(txtRate.value,RatePrecision);
        hid_RowEdit.value = "0";
        hidStkOutBPack.value="";
        return true;
    }
}
          
        
//    function fnChange()
//        {
//            var strerrmsg="";
//            fnGetGridElements();
//           
//                                    
//                if(trimAll(txtQty.value)=="") 
//                    txtQty.value="0";
//                if(trimAll(txtQty.value)==0) 
//                    strerrmsg+="Qty must be greater than zero\n";  
//                else if(parseFloat(txtQty.value)!=0)
//                    txtQty.value=custRound(txtQty.value,txtUOMScale.value);
////                    txtQty.focus(); 
//                if(trimAll(strerrmsg)=="")
//                    txtAmount.value = parseFloat(txtRate.value) * parseFloat(txtQty.value)         
//                         
//                if(strerrmsg!="")
//                    {
//                        alert("Enter Valid Data for.\n" +strerrmsg);
//                        return false;
//                    }
//                else
//                    {
//                        return true;
//                    }

//        }
        
            
function fnChange(flag)
{
    var strerrmsg="";
    fnGetGridElements();
    fnElements();
    
    if(flag==1)
    {
        if(trimAll(txtRate.value)=="") 
            txtRate.value="0";
        if(trimAll(txtRate.value)==0) 
            strerrmsg+="Rate must be greater than zero\n";  
        else if(parseFloat(txtRate.value)!=0)
            txtRate.value=custRound(txtRate.value,RatePrecision);
            
        if(fnIsValidNumber(txtRate.value)==false)
        {
            txtRate.value="";
            txtAmount.value="";
        }

        if(strerrmsg!="")
        {
            alert("Enter Valid Data for.\n" +strerrmsg);
            txtAmount.value = parseFloat(txtRate.value) * parseFloat(txtQty.value);
            fnreplacezero(txtRate);
            fnreplacezero(txtQty);
            fnreplacezero(txtAmount);
            return false;
        }
        if(trimAll(strerrmsg)=="")
        {
            txtAmount.value = parseFloat(txtRate.value) * parseFloat(txtQty.value);
            if(fnIsValidNumber(txtAmount.value)==false)
            {
                txtAmount.value="";
            }
            return true;
        }
    }
    
    if(flag==2)
    {
        if(trimAll(txtQty.value)=="") 
            txtQty.value="0";
        if(trimAll(txtQty.value)==0) 
            strerrmsg+="Qty must be greater than zero\n";  
        else if(parseFloat(txtQty.value)!=0)
            txtQty.value=custRound(txtQty.value,txtUOMScale.value);
            

        if(fnIsValidNumber(txtQty.value)==false)
        {
            txtQty.value="";
            txtAmount.value="";
        }   
        
        if(strerrmsg!="")
        {
            alert("Enter Valid Data for.\n" +strerrmsg);
            txtAmount.value = parseFloat(txtRate.value) * parseFloat(txtQty.value);
            fnreplacezero(txtRate);
            fnreplacezero(txtQty);
            fnreplacezero(txtAmount);
            return false;
        }
        if(trimAll(strerrmsg)=="")
        {
            if(parseFloat(txtQty.value)>0)
            {
                strParam =fnconcat("itemID" , OleDbTypeInteger  ,txtItemId.value,1);
                strParam +=fnconcat("Date" , OleDbTypeDBDate  ,txt_Date.value,1);
                fnCallWS("StockSOBService",strParam,"GetCommanRate",directresultCommanRate)


                strParam =fnconcat("itemID" , OleDbTypeInteger  ,txtItemId.value,1);
                strParam +=fnconcat("Qty" , OleDbTypeNumeric  ,txtQty.value,1);
                strParam +=fnconcat("StockPointID" , OleDbTypeInteger  ,cbo_StockPoint.value,1);
                strParam +=fnconcat("VoucherID" , OleDbTypeBigInt  ,hid_id.value,0);
                fnCallWS("StockSOBService",strParam,"GetCostPrice",directresultCostPrice)
            }
            
            txtAmount.value = parseFloat(txtRate.value) * parseFloat(txtQty.value);
            
            if(fnIsValidNumber(txtAmount.value)==false)
            {
                txtAmount.value="";
            }
            
            if(trimAll(hidreateoverride.value)=="1")
                txtRate.disabled=false;
            else
                txtRate.disabled=true;
                        
            return true
        }
    }

}

function directresultCommanRate(result)
{
    fnGetGridElements();
    strsalFRRate = result//stritemdet.split("^");
    txt_SaleRate.value=strsalFRRate;
}

function directresultCostPrice(result)
{
    fnGetGridElements();
    fnElements();
    stritemdet = result;
    strSalStock = stritemdet.split(",");
    //  alert("Cost Price: "+ strSalStock[0]+" Sale Rate : "+strsalFRRate);
    var strSaleRate="";
    var  GridBtnAdd =document.getElementById( ctrlstrgrid + "GridView_btnAdd");

    if(parseFloat(txtQty.value)>parseFloat(strSalStock[1]))
    {
        //Nathan 8-Jan-2010
        alert("Qty ("+ txtQty.value + " ) Should be <= Stock Qty (" + custRound(strSalStock[1],txtUOMScale.value) +" )");
        if(trimAll(hidreateoverride.value)=="1")
            txtRate.disabled=false;
        else
            txtRate.disabled=true;
        return false;
    }
    
//    if(trimAll(txt_SaleRate.value)<=0)
//    {
//        if(GridBtnAdd!=null)
//            GridBtnAdd.focus();
//            
//        txtRate.disabled=true;
//        alert("Common Sale Rate is not fixed for this Item");
//        return false;
//    }
    
        
    if (hidAdhocStkOutBranch.value == "1")
        txtRate.value=strsalFRRate;
    else if (hidAdhocStkOutBranch.value == "2")
        txtRate.value = parseFloat(strSalStock[0]);
    else if (hidAdhocStkOutBranch.value == "3")
    {
        
        if(parseFloat(txt_SaleRate.value)<parseFloat(strSalStock[0]))
        {
            alert("Sale Rate ("+ txt_SaleRate.value + " ) Should be > than Cost Price (" + custRound(strSalStock[0],RatePrecision) +" )");
            txtRate.value = "";
            txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
            txtAmount.value=custRound(txtAmount.value,RatePrecision);
            
            if(trimAll(hidreateoverride.value)=="1")
                txtRate.disabled=false;
            else
                txtRate.disabled=true;
                
            return false;

        }

        strSaleRate = (parseFloat(txt_SaleRate.value)/100)*85;
        
        if(parseFloat(strSaleRate)<parseFloat(strSalStock[0]))
        {
                
            txtRate.value = (parseFloat(txt_SaleRate.value)+parseFloat(strSalStock[0]))/2;
            txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
            txtAmount.value=custRound(txtAmount.value,RatePrecision);
            if(trimAll(hidreateoverride.value)=="1")
                txtRate.disabled=false;
            else
                txtRate.disabled=true;
        
        }
        else
            txtRate.value = strSaleRate;
        
    }    
    
        
    txtRate.value = custRound(txtRate.value,RatePrecision);
    txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
    txtAmount.value=custRound(txtAmount.value,RatePrecision);
    
    fnTruncateDecimal(txtRate);
    fnreplacezero(txtRate);
    fnreplacezero(txtAmount);
    
    if(trimAll(hidreateoverride.value)=="1")
        txtRate.disabled=false;
    else
        txtRate.disabled=true;    
    
}    
    
    

////    if(parseFloat(txt_SaleRate.value)<parseFloat(strSalStock[0]))
////    {
////        alert("Sale Rate ("+ txt_SaleRate.value + " ) Should be > than Cost Price (" + custRound(strSalStock[0],RatePrecision) +" )");
////        txtRate.value = "";
////        txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
////        txtAmount.value=custRound(txtAmount.value,RatePrecision);
////        
////        if(trimAll(hidreateoverride.value)=="1")
////            txtRate.disabled=false;
////        else
////            txtRate.disabled=true;
////            
////        return false;

////    }
////    else
////    {
////        strSaleRate = (parseFloat(txt_SaleRate.value)/100)*85;
////        if(parseFloat(strSaleRate)<parseFloat(strSalStock[0]) && (hidAdhocStkOutBranch.value == "3"))
////        {
////                
////            txtRate.value = (parseFloat(txt_SaleRate.value)+parseFloat(strSalStock[0]))/2;
////            txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
////            txtAmount.value=custRound(txtAmount.value,RatePrecision);
////            if(trimAll(hidreateoverride.value)=="1")
////                txtRate.disabled=false;
////            else
////                txtRate.disabled=true;
////        }
////        else
////        {
//////            if (hidAdhocStkOutBranch.value == "2")
//////                txtRate.value = parseFloat(strSalStock[0]);
//////            else
//////                txtRate.value = strSaleRate;
////                
////            if (hidAdhocStkOutBranch.value == "2")
////                txtRate.value = parseFloat(strSalStock[0]);
////            else if (hidAdhocStkOutBranch.value == "1")
////                txtRate.value=strsalFRRate;
////            else
////                txtRate.value = strSaleRate;
////                
//////            txtRate.value = strSaleRate
////            txtRate.value = custRound(txtRate.value,RatePrecision);
////            txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
////            txtAmount.value=custRound(txtAmount.value,RatePrecision);
////            if(trimAll(hidreateoverride.value)=="1")
////                txtRate.disabled=false;
////            else
////                txtRate.disabled=true;
////        }

////        fnTruncateDecimal(txtRate);
////        fnreplacezero(txtRate);
////        fnreplacezero(txtAmount);
////        if(fnIsValidNumber(txtAmount.value)==false)
////            txtAmount.value="";
////        if(trimAll(hidreateoverride.value)=="1")
////            txtRate.disabled=false;
////        else
////            txtRate.disabled=true;
////    }
////}
               
                 
function fnSelectItem(selIndex)
{
    
    fnElements();
    fnGetGridElements();

    if(selIndex==1)
    {
        if(trimAll(txtPartnumber.value)=="")
        {  
            alert("Enter Part Number");
            return false;
        }
            // postBackHiddenField(ctrlSecondstr+'HiddenSecondLevel');
        else
        {
    // -- New Part Number Related Ctrl -- //            
        var Itemcode = new Array();
        var strtxt=txtPartnumber.value;
        Itemcode = strtxt.split(",");
        if (Itemcode.length > 1)
        { 
            txtPartnumber.value = Itemcode[0];
            txtitem_id.value = Itemcode[1];

            if (cbo_Against.value=="1")
            {
                if (Itemcode[2] == txtPartnumberid.value) 
                {
                    var strParam = "";
                    strParam = fnconcat("itemCode", OleDbTypeVarChar, Itemcode[0], 1);
                    strParam +=fnconcat("Date" , OleDbTypeDBDate,txt_Date.value,1);
                    fnCallWS("StockSOBService",strParam,"fn_GetItemData","fn_RetItemDet") 
                }
                else 
                {
                    pnlPartNumber.style.display = "table-cell";
                    lblItems.innerText = "Selected Part No '" + Itemcode[0] + "' is now available as New Part No '" + Itemcode[3] + "' \nIf you want to switch to New Part No'" + Itemcode[3] + "' \nPress OK"

                    hidNewItemID.value = Itemcode[2];
                    hidNewPartNumber.value = Itemcode[3];
                    hidOLDItemID.value = txtPartnumberid.value;
                    hidOLDPartNumber.value = Itemcode[0];
                    if(hidStockFlag.value=="1")
                    {
                        btnCancel.style.display = "none";
                        btnOk.style.display = "none";
                        strParam = txtPartnumberid.value + ',' + Itemcode[2];
                        SearchList.fn_GetItemStock(strParam, fnReturnItemStock);
                    }
                }
            }
        }
        else
        {
            var strParam = "";
            strParam = fnconcat("itemCode", OleDbTypeVarChar, Itemcode[0], 1);
            strParam +=fnconcat("Date" , OleDbTypeDBDate,txt_Date.value,1);
            fnCallWS("StockSOBService",strParam,"fn_GetItemData","fn_RetItemDet") 
        }
        // -- New Part Number Related Ctrl -- //    
        }
        }
  
    
    if(selIndex==2)
    {
        if(trimAll(txt_RQNo.value)=="")
        {
            alert("Enter RQ Number");
            return false;
        }
        else
        {
            txt_RQID.value=txt_RQNoid.value;
            return true;
        }   
    }
     
    if(selIndex==3)
    {
        if(trimAll(txt_RQNo.value)=="")
        {
            alert("Enter RQ Number");
            return false;
        }
        if (ddRQItem.value == "-1") {
            alert("Select an Item");
            txtItem.value = "";
            txtRate.value = "";
            txtQty.value = "";
            txtuom.value = "";
            txtAmount.value = "";
            return false;
        }
        else {
            fnGetGridElements();
            var Itemcode = new Array();
            var strtxt = ddRQItem.value;
            Itemcode = strtxt.split(",");
            if (Itemcode.length > 1) {
                ddRQItem.value = Itemcode[0];
                txtitem_id.value = Itemcode[1];
                strParam = fnconcat("StockRequestDetailID", OleDbTypeInteger, ddRQItemid.value, 1);
                strParam += fnconcat("Date", OleDbTypeDBDate, txt_Date.value, 1);
                strParam += fnconcat("StockOutBID", OleDbTypeInteger, hid_id.value, 1);
                fnCallWS("StockSOBService", strParam, "fn_GetStockRequestpartnoDet", "fn_RetStockRequestpartnoDet")
            }
        }
    }  
    if(selIndex==4)
    {
        if (cbo_Against.value == 2) {
            if (trimAll(txt_RQNo.value) == "") {
                alert("Enter RQ Number");
                return false;
            }
            if (ddRQItem.value == "-1") {
                alert("Select an Item");
                txtItem.value = "";
                txtRate.value = "";
                txtQty.value = "";
                txtuom.value = "";
                txtAmount.value = "";
                return false;
            }
            else {
                fnGetGridElements();
                var Itemcode = new Array();
                var strtxt = txtitem.value;
                Itemcode = strtxt.split(",");
                if (Itemcode.length > 1) {
                    txtitem.value = Itemcode[0];
                    ddRQItem.value = Itemcode[1];
                    ddRQItemid.value = txtitem_id.value
                    strParam = fnconcat("StockRequestDetailID", OleDbTypeInteger, ddRQItemid.value, 1);
                    strParam += fnconcat("Date", OleDbTypeDBDate, txt_Date.value, 1);
                    strParam += fnconcat("StockOutBID", OleDbTypeInteger, hid_id.value, 1);
                    fnCallWS("StockSOBService", strParam, "fn_GetStockRequestpartnoDet", "fn_RetStockRequestpartnoDet")
                }
            }
        }
    if(cbo_Against.value == 1)
    {
        if(trimAll(txtitem.value)=="")
        {  
            alert("Enter Item Name");
            return false;
        }
        else
        {
    // -- New Part Number Related Ctrl -- // 
        fnGetGridElements();           
        var Itemcode = new Array();
        var strtxt=txtitem.value;
        Itemcode = strtxt.split(",");
        if (Itemcode.length > 1) {
            txtitem.value = Itemcode[0];
            txtPartnumber.value = Itemcode[1];
            txtPartnumberid.value = txtitem_id.value;
            if (cbo_Against.value == "1") {
                if (Itemcode[2] == txtitem.value) {
                    var strParam = "";
                    strParam = fnconcat("itemCode", OleDbTypeVarChar, Itemcode[0], 1);
                    strParam += fnconcat("Date", OleDbTypeDBDate, txt_Date.value, 1);
                    fnCallWS("StockSOBService", strParam, "fn_GetItemData", "fn_RetItemDet")
                }
            }
        }
       }
    }
    }
}
                
                
function fn_RetStockRequestpartnoDet(result)
{
    fnGetGridElements();
    var stritemdet = result;
    var stritems = stritemdet.split("^");
    if (stritems.length !=0)
    {
        RQDetailid.value=stritems[0];
        txtitem.value=stritems[1];
        txtItemId.value=stritems[2];
        txtQty.value=custRound(stritems[3],stritems[7]);
        txt_SaleRate.value=stritems[4];
        txtuom.value=stritems[6];
        txtuomid.value=stritems[5];
        txtUOMScale.value=stritems[7];
        txt_SerialNoType.value = stritems[8];
        txt_SerialNoName.value = stritems[9];
        txt_SaleRate.value=custRound(txt_SaleRate.value,RatePrecision);
        fnreplacezero(txtQty);
        fnreplacezero(txt_SaleRate);
        fnChange(2);
        //fnchange(2);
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

        txtitem.value = stritems[0];
        txtItemId.value = stritems[1];
        txtQty.value = stritems[2];
        txt_SaleRate.value = stritems[3];
        //txtSaleRate=stritems[3];
        txtuom.value = stritems[4];
        txtuomid.value = stritems[5];
        txtUOMScale.value = stritems[6];
        txtAmount.value = "";
        txt_SerialNoType.value = stritems[7];
        txt_SerialNoName.value = stritems[8];
        txtQty.value=custRound(txtQty.value,txtUOMScale.value);
        //txtRate.value=custRound(txtRate.value,RatePrecision);
        //txtAmount.value = parseFloat(txtRate.value) * parseFloat(txtQty.value) 
        fnreplacezero(txtQty);
        //fnreplacezero(txtRate);
        fnreplacezero(txtAmount);

    }

}
                
function fnvalidatepartnumber(selIndex)
{
   
    fnElements();
    fnGetGridElements();
    var strerrmsg="";
    if(selIndex == 1)
    {
    if(cbo_StockPoint.value=="-1")
        strerrmsg+="StockPoint \n";
        
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        cbo_StockPoint.focus();
        return false;
    }
    else
    {
        return true;
     }   
     }
    if(selIndex == 2)
    {
    if(cbo_Against.value == 1)
    {
    if(cbo_StockPoint.value=="-1")
        strerrmsg+="StockPoint \n";
    }
    else if(cbo_Against.value == 2)
    {
    if(cbo_StockPoint.value=="-1")
        strerrmsg+="StockPoint \n";
    if(txt_RQNoid.value=="")
        strerrmsg+="StockRequestNo \n";
    }
      if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        if(cbo_StockPoint.value=="-1")
        {
            cbo_StockPoint.focus();
        }
        else if(document.getElementById(Gridctrlstr+"txt_RQNo_id").value == "")
        {
            document.getElementById(Gridctrlstr+"txt_RQNo_txtsearch").focus();
        }
        return false;
    }
    else
    {
    
          txt_Param = document.getElementById(Gridctrlstr + "txt_Item_webfnparam");
          txt_RQNo = document.getElementById(Gridctrlstr + "txt_RQNo_txtsearch");
          txt_RQID = document.getElementById(Gridctrlstr + "txt_RQID");
        //txt_Param.value=",'" + txt_RQNo.value + "'" + "," + txt_RQID.value +"," + hid_id.value;
        txt_Param.value= "," + txt_RQID.value +"," + hid_id.value +"," + cbo_Against.value;
        return true;
     } 
     }
      
        
}
      
function fnclearCtrl()
{
    fnGetGridElements();
    txtitem.value="";
    txtItemId.value="";
    txtQty.value="";
    txtUOMScale.value="";
    txtuom.value="";
    txtRate.value="";
    txt_SaleRate.value="";
}
     
     //Selvakumar -25-Mar-2011
function fnvalidatepartnumberCHK()
{
    fnElements();
    fnGetGridElements();  
 
    var strerrmsg="";
    if(cbo_StockPoint.value=="-1")
        strerrmsg+="StockPoint \n";
    if(txt_RQNoid.value=="")
        strerrmsg+="StockRequestNo \n";    

    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        if(cbo_StockPoint.value=="-1")
        {
            //cbo_StockPoint.focus();
        }
        else if(document.getElementById(Gridctrlstr+"txt_RQNo_id").value == "")
        {
            document.getElementById(Gridctrlstr+"txt_RQNo_txtsearch").focus();
        }
        return false;
    }
    else
    { 
  
        txt_Param=document.getElementById(Gridctrlstr+"dd_RQItem_RQDetailId_webfnparam");          
        txt_RQNo=document.getElementById(Gridctrlstr+"txt_RQNo_txtsearch");
        txt_RQID=document.getElementById(Gridctrlstr+"txt_RQID");
        //txt_Param.value=",'" + txt_RQNo.value + "'" + "," + txt_RQID.value +"," + hid_id.value;
        txt_Param.value= "," + txt_RQID.value +"," + hid_id.value;
        return true;
    }         
}

function validateSRNo()
{    
    fnElements();
    fnGetGridElements();
    var strerrmsg="";
    if(cbo_StockPoint.value=="-1")
        strerrmsg+="StockPoint \n";

    if(cbo_BranchT0.value=="-1")
        strerrmsg+="BranchTO \n";

    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        //cbo_StockPoint.focus();
        return false;
    }
    else
    {
        txt_Param = document.getElementById(Gridctrlstr+"txt_RQNo_webfnparam");
        txt_Param.value="," + hid_id.value + ",'" + txt_Date.value + "'" + "," + cbo_BranchT0.value;
        return true;
    }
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
        strParam = fnconcat("itemCode", OleDbTypeVarChar, hidOLDPartNumber.value, 1);
        strParam += fnconcat("Date", OleDbTypeDBDate, txt_Date.value, 1);
        fnCallWS("StockSOBService", strParam, "fn_GetItemData", "fn_RetItemDet") 
     }
    else if (flagIndex == 1) 
    {
        txtPartnumberid.value = hidNewItemID.value;
        txtPartnumber.value = hidNewPartNumber.value;
        fnCallWS("SearchList", hidNewItemID.value, "fnGetPartno", fndirectresultNew)
//        strParam = fnconcat("itemCode", OleDbTypeVarChar, hidNewPartNumber.value, 1);
//        strParam +=fnconcat("Date" , OleDbTypeDBDate,txt_Date.value,1);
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
        fnSelectItem(1);
    }
}





function fnPacking() {
    fnGetGridElements();
    if (trimAll(txt_Packing.value) == "0")
        txt_Packing.value = "";

    if (trimAll(txt_Packing.value) != "")
        txt_Packing.value = parseInt(txt_Packing.value);
}

function fnSerialnoPopup() {
    fnGetGridElements();
    fnElements();
    //    fnvalidatepartnumberCHK();
    var strerrmsg = "";


    if (trimAll(txt_Packing.value) == "0")
        txt_Packing.value = "";

    if (trimAll(txtQty.value) == "0")
        txtQty.value = "";

    if (trimAll(txtQty.value) == "")
        strerrmsg += "Quantity \n";

    if (trimAll(txt_SerialNoType.value) == "0")
        strerrmsg += "This Item not valid for Serial No \n";

    if (trimAll(txt_SerialNoType.value) == "2")
        if (trimAll(txt_Packing.value) == "")
        strerrmsg += "PKG \n";

    if (strerrmsg != "") {
        alert("Enter following details\n" + strerrmsg);
        postBackHiddenField(ctrlBasestr + "hidSerialSessClear");
        return false;
    }
    else {
        HidSIBQty.value = "";
        hidStkOutBPack.value = "";
        HidItemID.value = "";
        HidPartNumber.value="";
        HidStkInBDetailID.value = "";
        HidSIBQty.value = txtQty.value;
        hidStkOutBPack.value = txt_Packing.value;
        HidItemID.value = txtItemId.value;
        if(cbo_Against.value=="1")
        {
         HidPartNumber.value=txtPartnumber.value; 
        }
        else
        {
         HidPartNumber.value=ddRQItem.value; 
        }
        HidStkInBDetailID.value = RQDetailid.value;
        HidSNoType.value = txt_SerialNoType.value;
        HidSerialType.value = txt_SerialNoType.value;
        postBackHiddenField(ctrlBasestr + "HidSerialNo");
        return true;
    }
}

function fnSnoAddClear() {
    lblQtyErrMsg = document.getElementById(ctrlBasestr + "lblQtyErrMsg");
    lblQtyErrMsg.value = "";
    pnlSerialNo = document.getElementById(ctrlBasestr + "pnlSerialNo");
    pnlSerialNo.style.display = "none";
    postBackHiddenField(ctrlBasestr + "hidSerialSessClear");
    postBackHiddenField(ctrlBasestr + "HidSNoSessionClear");
}

function fnSnoAdd() {
    fnGetGridElements();
    var grdSerialNo = document.getElementById(ctrlBasestr + "grdSerialNo");
    var strerrmsg = "";
    var txtSerialNoQty = "0.00";
    var txt_SnoQty = "";
    var intCountOffSNo = "";
    if (grdSerialNo != null && grdSerialNo.rows.length > 0) {
        for (inti = 0; inti <= grdSerialNo.rows.length - 2; inti++) {
            if ((inti + 2) < 10)
                strPrefix = "grdSerialNo_ctl0";
            else
                strPrefix = "grdSerialNo_ctl";

            txtSerialNo = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_txtSerialNo");
            txt_SnoQty = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_txtQuantity");
            txtSerialNoQty = parseFloat(txtSerialNoQty) + parseFloat(txt_SnoQty.value);
            txt_SnoHidQuantity=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_HidQuantity");
            UsrCtrlSerialNo = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_UsrCtrlSerialNo_txtsearch");
            UsrCtrlSerialNoID = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_UsrCtrlSerialNo_id");

            //        if(trimAll(txtSerialNo.value)=="")
            //                strerrmsg="SerialNo should not be Empty \n";

            if ((trimAll(UsrCtrlSerialNoID.value) == "") || (trimAll(UsrCtrlSerialNoID.value) == "0"))
                strerrmsg = "SerialNo should not be Empty \n";

            if (trimAll(txt_SnoQty.value) == "")
                strerrmsg = strerrmsg + "Quantity should not be Empty \n";
                
            if(parseInt(UsrCtrlSerialNoID.value)>=1)
            if(txt_SerialNoType.value=="3")
            {
                if(trimAll(txt_SnoHidQuantity.value)!="" && trimAll(txt_SnoQty.value)!="")
                {
                    if(parseFloat(txt_SnoQty.value)>parseFloat(txt_SnoHidQuantity.value))
                        strerrmsg= strerrmsg + txtSerialNo.value+ " - Quantity should be Less then Batch Quantity ("+txt_SnoHidQuantity.value+ ")\n";
                }
            }          

            if (strerrmsg != "") {
                HidSerialFlag.value = "";
                alert("Enter Valid Data for \n" + strerrmsg);
                postBackHiddenField(ctrlBasestr + "HidSNoSessionAdd");
                return false;
            }
        }

        txt_Packing.value = grdSerialNo.rows.length - 1;
        hidStkOutBPack.value = grdSerialNo.rows.length - 1;
        HidSerialFlag.value = "1";
    }
    else {
        txt_Packing.value = "";
        hidStkOutBPack.value = "";
        HidSerialFlag.value = "";
    }
    txtQty.value = txtSerialNoQty;
    //    fnChangeQtyRate(1);
    fnChange(1);
    postBackHiddenField(ctrlBasestr + "HidSNoSessionAdd");
}


function fnSeSNoItemValidation() {
    fnGetGridElements();
    var grdSerialNo = document.getElementById(ctrlBasestr + "grdSerialNo");
    for (inti = 0; inti <= grdSerialNo.rows.length; inti++) {

        if ((inti + 2) < 10)
            strPrefix = "grdSerialNo_ctl0";
        else
            strPrefix = "grdSerialNo_ctl";
        document.getElementById(Gridctrlstr + "txt_SONO_id")

        txtParam = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_UsrCtrlSerialNo_webfnparam");
        txtParam.value = "," + txtItemId.value + "," + txt_SerialNoType.value + "," + cbo_StockPoint.value + "," + chkShowAllBatch.checked + "," + RQDetailid.value;
    }
}

function fnSerialNoselected() {

    var grdSerialNo = document.getElementById(ctrlBasestr + "grdSerialNo");
    var strerrmsg = "";
    var txtSerialNo = "";

    for (inti = 0; inti <= grdSerialNo.rows.length - 1; inti++) {
        if ((inti + 2) < 10)
            strPrefix = "grdSerialNo_ctl0";
        else
            strPrefix = "grdSerialNo_ctl";

        txtSerialNo = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_txtSerialNo");
        UsrCtrlSerialNo = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_UsrCtrlSerialNo_txtsearch");
        UsrCtrlSerialNoID = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_UsrCtrlSerialNo_id");
        txtQty = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_txtQuantity");
        txtHidQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_HidQuantity");
        txtEHSerialID = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_txtEHSerialID");
        var strQtySplit = UsrCtrlSerialNoID.value;

        if (strQtySplit != "") 
        {
            var strQty = strQtySplit.split(":");

            if (fnIsValidNumber(strQty[1]) == true) 
            {
                txtEHSerialID.value = strQty[0];
                txtQty.value = strQty[1];
                txtHidQty.value=strQty[1];
            }
        }
        txtSerialNo.value = UsrCtrlSerialNo.value;
    }
}

function fnSerialNochange() {
}

function fnBatch() {
}

function fnSnoAfterQty() {
    fnGetGridElements();
    fnElements();
    txtQty.value = HidAllowedSNQty.value;
}    