  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_" ;
  var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
  var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     
      
  var txtPartnumber;
  var txtPartnumberID;
  var txtItem;
  var ddInvItemDetailId;
  var txtRate;
  var txtQty;
  var txtuom;
  var txtuomid;
  var txtAmount;
  var txtInvoiceNo;
  var txtInvID;
  var lblMsg;
  var SelItem; 
  var txt_ChangeIndex;     
  var Hid_PopUp;
  var txtUOMScale;
  var txt_CR;
  var txt_AllowDeletion;
  var txt_VatPer;
  var txt_taxid;
  var txt_Packing;
  var txt_SerialNoType;
  var txt_SalesRetDetailId;
  var txt_Saleid;
  var txt_SaleDetailID;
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
   
  var txt_Item_id;
  var txt_ItemID;
  var hid_invid;
  var cbo_Invoicetype;
  var grdSerialNo;
  var txt_SerialNoName;
  var txt_SORef;
  var HidPartNumber;
  
  var chkIsGST;
   var txt_Commoditycode;
    
     var txt_CommodityID_id;
    
function fnGeneral()
{

}

function fnGetGridElements()
{
    txtPartnumber=document.getElementById(Gridctrlstr+"txt_PartNumber_txtsearch");
    txtPartnumberID=document.getElementById(Gridctrlstr+"txt_PartNumber_id");
    txtItem=document.getElementById(Gridctrlstr+"txt_Item_txtsearch");
    txt_Item_id=document.getElementById(Gridctrlstr+"txt_Item_id");
    txt_ItemID=document.getElementById(Gridctrlstr+"txt_Itemid");
    txt_SalesRetDetailId=document.getElementById(Gridctrlstr+"txt_SalesRetDetailId");
    txt_Saleid=document.getElementById(Gridctrlstr+"txt_Saleid");
    txt_SaleDetailID=document.getElementById(Gridctrlstr+"txt_SaleDetailID");
    txtRate=document.getElementById(Gridctrlstr+"txt_Rate");
    txtQty=document.getElementById(Gridctrlstr+"txt_Qty");
    txtuom=document.getElementById(Gridctrlstr+"txt_uom");
    txtuomid=document.getElementById(Gridctrlstr+"txt_uomid");
    txtAmount=document.getElementById(Gridctrlstr+"txt_Amount");
    txt_AllowDeletion=document.getElementById(Gridctrlstr+"txt_AllowDeletion");
    txtUOMScale=document.getElementById(Gridctrlstr+"txt_UOMScale");
    txt_VatPer=document.getElementById(Gridctrlstr+"txt_VatPer");
    txt_taxid=document.getElementById(Gridctrlstr+"txt_taxid");
    txt_CR=document.getElementById(Gridctrlstr+"txt_CR");
    txt_Packing=document.getElementById(Gridctrlstr+"txt_Packing");     
    txt_SerialNoType=document.getElementById(Gridctrlstr+"txt_SerialNoType");
    txt_SerialNoName=document.getElementById(Gridctrlstr+"txt_SerialNoName");
    txt_SORef=document.getElementById(Gridctrlstr+"txt_SORef");
    txtInvoiceNo=document.getElementById(ctrlBasestr+"txtInvoiceNo");
    txt_ChangeIndex=document.getElementById(ctrlSecondstr+"txtChangeIndex");

    hid_invid=document.getElementById(ctrlBasestr+"hidinvid");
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
    txt_Commoditycode=document.getElementById(Gridctrlstr+"txt_Commoditycode");
    txt_CommodityID_id = document.getElementById(Gridctrlstr + "txt_CommodityID");
    btn_SerialNo = document.getElementById(Gridctrlstr + "btn_SerialNo");
}

function fnGridValidate()
{
    var strerrmsg="";
    fnGetGridElements();
    fnGridBtnCtrl(false, ctrlstr);
    var txtSerialNoQty="0.00";
    if(fnRestrictSplChars()==false)
        return false;
    
    fnreplacezero(txtRate);
    if(fnIsValidNumber(txtRate.value)==false)
        txtRate.value="";
    
    fnreplacezero(txtQty);
    if(fnIsValidNumber(txtQty.value)==false)
        txtQty.value="";
                    
    fnreplacezero(txtAmount);
    if(fnIsValidNumber(txtAmount.value)==false)
        txtAmount.value="";
        
    if(trimAll(txtPartnumber.value)=="") 
        strerrmsg+="Part Number\n";
        
    if(trimAll(txtRate.value)=="") 
        strerrmsg+="Rate\n";
        
    if(trimAll(txtQty.value)=="") 
        strerrmsg+="Qty\n";
        
    if(trimAll(txtAmount.value)=="") 
        strerrmsg+="Amount\n";
        
    if(txt_SerialNoType.value!="0")
        if(trimAll(HidSerialFlag.value)!="1")
            strerrmsg+="Serial Number details\n";
            
    if((txt_Packing.value=="") && (txt_SerialNoType.value!="0"))
           strerrmsg+="pkg\n"; 
    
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
    var strtemp = HidSerialFlag.value;
    
//    if(trimAll(hid_RowEdit.value)!="0")
//    { 
        if(trimAll(txt_SerialNoType.value)!="0")
        {
            if (parseFloat(txtQty.value) != parseFloat(HidAllowedInvQty.value))
               strerrmsg+="Qty must be match with SerialNo Qty\n";
        
//            if(trimAll(txt_SerialNoType.value)=="2")
//            { 
                if(parseFloat(txt_Packing.value)!=parseFloat(HidInvPack.value))
                    strerrmsg+="Pkg must be match with SerialNo Pkg\n"; 
//            }
        }
//    } 
    
    if(trimAll(txt_Packing.value)=="")
        txt_Packing.value=0;
        
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        fnGridBtnCtrl(true, ctrlstr);
        return false;
    }
    else
    {
        HidSerialFlag.value="";
        hid_RowEdit.value = "0";
        HidAllowedInvQty.value="";        
        return true;
    }
}
        
//        function fnChange()
//        {
//            var strerrmsg="";
//            fnGetGridElements();
//            
//            if(trimAll(txtRate.value)=="") 
//                strerrmsg+="Rate\n";
//            else if(parseFloat(txtRate.value)!=0)
//                if(!fn2Decimal(txtRate.value))
//                    strerrmsg+="Rate - 9999999.99 \n";
//                    
//            if(trimAll(txtQty.value)=="") 
//                strerrmsg+="Qty\n";
//            else if(parseFloat(txtQty.value)!=0)
//                if(!fn2Decimal(txtQty.value))
//                    strerrmsg+="Qty - 9999999.99 \n";
//                    
//            if(trimAll(strerrmsg)=="")
//                txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
//                
//            if(strerrmsg!="")
//            {
//                alert("Enter Valid Data for.\n" +strerrmsg);
//                return false;
//            }
//            else
//                return true;
//        }
function fnChange(flag)
{
    var strerrmsg="";
    fnGetGridElements();
    if(flag=="1")
    {
        if(fnIsValidNumber(txtRate.value)==false)
            txtRate.value="";
        
        if(trimAll(txtRate.value)=="") 
             strerrmsg+="Rate Should be Greater than 0 \n";
        
        if(strerrmsg!="")
        {
            txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
            fnreplacezero(txtRate);
            fnreplacezero(txtQty);
            fnreplacezero(txtAmount);
            if(fnIsValidNumber(txtAmount.value)==false)
                txtAmount.value="";
            alert("Enter Valid Data for.\n" +strerrmsg);
            return false;
        }
        if(strerrmsg=="")
        {
            txtRate.value=custRound(txtRate.value,RatePrecision);
            txtQty.value=custRound(txtQty.value,txtUOMScale.value);
            txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
            txtAmount.value=custRound(txtAmount.value,RatePrecision);
            fnreplacezero(txtRate);
            fnreplacezero(txtQty);
            fnreplacezero(txtAmount);
            if(fnIsValidNumber(txtAmount.value)==false)
                txtAmount.value="";
            return true;
        }
            
    }
    if(flag=="2")
    {   
        if(fnIsValidNumber(txtQty.value)==false)
            txtQty.value="";
        
        if(trimAll(txtQty.value)=="") 
             strerrmsg+="Qty Should be Greater than 0 \n";
        
        if(strerrmsg!="")
        {
            txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
            fnreplacezero(txtRate);
            fnreplacezero(txtQty);
            fnreplacezero(txtAmount);
            if(fnIsValidNumber(txtAmount.value)==false)
                txtAmount.value="";
            alert("Enter Valid Data for.\n" +strerrmsg);
            return false;
        }
        if(strerrmsg=="")
        {
            txtRate.value=custRound(txtRate.value,RatePrecision);
            txtQty.value=custRound(txtQty.value,txtUOMScale.value);
            txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
            txtAmount.value=custRound(txtAmount.value,RatePrecision);
            fnreplacezero(txtRate);
            fnreplacezero(txtQty);
            fnreplacezero(txtAmount);
            if(fnIsValidNumber(txtAmount.value)==false)
                txtAmount.value="";
            return true;
        }
    }
}
        
function fnvalidatepartnumber(selIndex)
{
    fnElements();
    fnGetGridElements();        
    var strerrmsg = "";
        
    if(document.getElementById(ctrlBasestr+"usrctrlCustomer_id").value == "")
    {
        strerrmsg+="Customer Name\n";       
    }
    if(cbo_StockPoint.value=="-1")
    {
        strerrmsg+="StockPoint\n";       
    }
   
    if(trimAll(txtInvoiceNo.value)=="")
    {  
        strerrmsg +="Invoice Number\n";
    }
      
    if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        if(document.getElementById(ctrlBasestr+"usrctrlCustomer_id").value == "")
        document.getElementById(ctrlBasestr+"usrctrlCustomer_txtsearch").focus();
        return false;
      
    }
    else
    {
        if(selIndex==1)
        {
            txt_Param = document.getElementById(Gridctrlstr + "txt_PartNumber_webfnparam");
            txtInvoiceNo=document.getElementById(ctrlBasestr+"txtInvoiceNo");
            txt_CustomerID=document.getElementById(ctrlBasestr+"usrctrlCustomer_id");
            cbo_Invoicetype=document.getElementById(ctrlBasestr+ "cboInvoiceType");
            chkIsGST=document.getElementById(ctrlBasestr+ "chkIsGST");
             if(chkIsGST.checked==true)
            {
            GST = 1;
            }
            else
            {
            GST=0;
            }
            txt_Param.value=",'" + txtInvoiceNo.value +"',"+ txt_CustomerID.value +","+ cbo_Invoicetype.value;
        }
        else
        {
            txt_Param=document.getElementById(Gridctrlstr+"txt_Item_webfnparam");
            txtInvoiceNo=document.getElementById(ctrlBasestr+"txtInvoiceNo");
            txt_CustomerID=document.getElementById(ctrlBasestr+"usrctrlCustomer_id");
            cbo_Invoicetype=document.getElementById(ctrlBasestr+ "cboInvoiceType");
            chkIsGST=document.getElementById(ctrlBasestr+ "chkIsGST");
            if(chkIsGST.checked==true)
            {
            GST = 1;
            }
            else
            {
            GST=0;
            }
            txt_Param.value=",'" + txtInvoiceNo.value +"',"+ txt_CustomerID.value +","+ cbo_Invoicetype.value;
        }
        return true;
     } 
}
        
function fnSelectItem(selIndex)
{
    
    fnGetGridElements();
    txt_ChangeIndex.value=selIndex;
    hid_RowEdit.value = "0";
    
    if(trimAll(txtInvoiceNo.value)=="")
    {  
        alert("Enter Invoice Number");
        return false;
    }
    if(selIndex==1)
    {
//////        var Itemcode = new Array();
//////        var strtxt=txtPartnumber.value;
//////        Itemcode = strtxt.split(",");
//////        txtPartnumber.value = Itemcode[0];
//////                        
//////        var ItemSalID = new Array();
//////        var strDet=txtPartnumberID.value;
//////        ItemSalID = strDet.split("^");
//////        txtPartnumberID.value = ItemSalID[0]; 
//////        hid_invid.value = ItemSalID[1];
//////        var strParam="";
//////        strParam =fnconcat("SaleID" , OleDbTypeInteger, ItemSalID[1],1);
//////        strParam +=fnconcat("ItemID" , OleDbTypeVarChar  ,ItemSalID[0],0);
//////        fnCallWS("SalesReturnService",strParam,"GetSalRetItemData","fn_RetItemDet")

        
        var PartNO = new Array();
        var strPNOtxt=txtPartnumber.value;
        PartNO = strPNOtxt.split("/");
        if (PartNO.length > 1) {
            txtPartnumber.value = PartNO[0];
            txt_SORef.value = PartNO[1];

            var Itemcode = new Array();
            var strtxt = txtPartnumberID.value;
            Itemcode = strtxt.split("/");
            if (Itemcode.length > 1) {
                txtPartnumberID.value = Itemcode[0];
                txt_SaleDetailID.value = Itemcode[1];
                hid_invid.value = Itemcode[2];
                var strParam = "";
                strParam = fnconcat("SaleDetailID", OleDbTypeBigInt, Itemcode[1], 0);
                fnCallWS("SalesReturnService", strParam, "GetSalRetItemData", "fn_RetItemDet")
            }
        }
        
    }
    if(selIndex==2)
    {
//////        var Itemcode = new Array();
//////        var strtxt=txtItem.value;
//////        Itemcode = strtxt.split(",");
//////        txtItem.value = Itemcode[0];
//////        
//////        var ItemSalID = new Array();
//////        var strDet=txt_Item_id.value;
//////        ItemSalID = strDet.split("^");
//////        txt_Item_id.value = ItemSalID[0]; 
//////        hid_invid.value = ItemSalID[1];
//////        var strParam="";
//////        strParam =fnconcat("SaleID" , OleDbTypeInteger, ItemSalID[1],1);
//////        strParam +=fnconcat("ItemID" , OleDbTypeVarChar  ,ItemSalID[0],0);
//////        fnCallWS("SalesReturnService",strParam,"GetSalRetItemData","fn_RetItemDet")

        if(trimAll(txtItem.value)=="")
        {  
            alert("Enter Item");
            return false;
        }
        else
        {
            var ItemDet = new Array();
            var strItemtxt=txtItem.value;
            ItemDet = strItemtxt.split("/");
            if (ItemDet.length > 1) {
                var PartNO = new Array();
                PartNO = ItemDet[0].split(",")
                if (PartNO.length > 1) {
                    txtPartnumber.value = PartNO[1]
                    txt_SORef.value = ItemDet[1];

                    var Itemcode = new Array();
                    var strtxt = txt_Item_id.value;
                    Itemcode = strtxt.split("/");
                    if (Itemcode.length > 1) {
                        txt_Item_id.value = Itemcode[0];
                        txt_SaleDetailID.value = Itemcode[1];
                        hid_invid.value = Itemcode[2];
                        var strParam = "";
                        strParam = fnconcat("SaleDetailID", OleDbTypeBigInt, Itemcode[1], 0);
                        fnCallWS("SalesReturnService", strParam, "GetSalRetItemData", "fn_RetItemDet")
                    }
                }
            }
        }
        
        
    }
}
        
function fn_RetItemDet(result)
{
    fnGetGridElements();
    var stritemdet = result;
    
//////////    if (result == "Not Allowed")
//////////    {
//////////        alert("This Serial No Item Against DcSales to Invoice, Please contact Ideatec/n");
//////////        return false;
//////////    }
       
    var stritems = stritemdet.split("^");
    if (stritems.length !=0)
    {
        fnTruncateDecimal(txtRate);
        txtPartnumber.value = stritems[0];
        txtPartnumberID.value = stritems[2];
        txtItem.value = stritems[1];
        HidItemID.value = stritems[2];
        txt_ItemID.value = stritems[2];
        txt_Item_id.value = stritems[2];
        txt_SalesRetDetailId.value = stritems[3];
        
        txt_Saleid.value = stritems[4];
        txt_SaleDetailID.value = stritems[5];
        txtRate.value = stritems[6];
        txtQty.value = stritems[7];
        txtuom.value = stritems[8];
        txtuomid.value = stritems[9];
        txtAmount.value = stritems[10];
        txt_AllowDeletion.value = stritems[11];
        txtUOMScale.value = stritems[12];
        txt_VatPer.value = stritems[13];
        txt_taxid.value = stritems[14];
        txt_CR.value = stritems[15];
        txt_Packing.value = stritems[16];
        txt_SerialNoType.value = stritems[17];
        HidSerialType.value=stritems[17];
        txt_SerialNoName.value=stritems[18];
        txt_Commoditycode.value=stritems[20];
       
        txt_CommodityID_id.value=stritems[19];
        txtRate.value=custRound(txtRate.value,RatePrecision);
        txtAmount.value=custRound(txtAmount.value,RatePrecision);
        
        fnreplacezero(txtRate);
//        fnreplacezero(strqty);
        fnreplacezero(txtAmount);
    }
}

function ctrlColor()
{
//            fnGetGridElements();
//            var rateover = document.getElementById(ctrlBasestr+"hidreateoverride"); 
//            if(txt_CR.value=="1")
//            {
//                txtRate.className=CustomerRateCtrl;
//            }
//            if(txt_CR.value=="2" )
//            {
//                txtRate.className=ItemRateCtrl;
//            }
//            if(txt_CR.value=="4")
//            {
//            txtRate.className=ChangedRateCtrl;
//            }
//            if(txt_CR.value=="3")
//            {
//            txtRate.className=WithOutItemRateCtrl;
//            }
}

function fncolorgrid()
{
//            fnGetGridElements();
//            gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
//            if (gv_ID!= null)
//            {
//                for(i=0;i<gv_ID.rows.length;i++)
//                {            
//                    if (gv_ID.rows(i).cells(15).innerText == "1")
//                        gv_ID.rows(i).cells(6).className=CustomerRate;

//                    if (gv_ID.rows(i).cells(15).innerText == "2")
//                        gv_ID.rows(i).cells(6).className=ItemRate;

//                    if (gv_ID.rows(i).cells(15).innerText == "3")
//                        gv_ID.rows(i).cells(6).className=WithOutItemRate;

//                    if (gv_ID.rows(i).cells(15).innerText == "4")
//                        gv_ID.rows(i).cells(6).className=ChangedRate ;
//                }
//                ctrlColor();
//                txtRate.style.cssClass="grid_color";
//            }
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
        HidPartNumber.value="";
        HidSIDetailID.value="";
        
        HidInvQty.value=txtQty.value;
        HidInvPack.value=txt_Packing.value;
        HidItemID.value=txt_ItemID.value;
        HidPartNumber.value=txtPartnumber.value;
        
        if (trimAll(txt_SaleDetailID.value)=="")
        {
           HidSIDetailID.value="0"
        }
        else
        {
            HidSIDetailID.value=txt_SaleDetailID.value;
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
        txtParam.value =","+ txt_ItemID.value + "," + txt_SerialNoType.value + "," + cbo_StockPoint.value + "," + document.getElementById(Gridctrlstr+"txt_SaleDetailID").value + "," + txt_Saleid.value;
        
////        txtParam.value =","+txt_ItemID.value + "," + txt_SerialNoType.value + "," + cbo_StockPoint.value + "," + chkShowAllBatch.checked + "," + document.getElementById(Gridctrlstr+"txt_DCSID").value;
        
    }
//           fnCallWSParam("SearchList",txt_ItemID.value,"GetSerialNoItemID","fnSerialNo")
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