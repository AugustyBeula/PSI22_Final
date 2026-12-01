var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var ctrlstr = masterctrl + "_" + contentholder + "_" + "THIRDLEVEL" + "_" + "SECONDLEVEL" + "_";
var ctrlBasestr = masterctrl + "_" + contentholder + "_";
var ctrlhstr = masterctrl + "_" + contentholder + "_" + "THIRDLEVEL" + "_" + "HiddenSecondLevel";
var Gridctrlstr = masterctrl + "_" + contentholder + "_" + "THIRDLEVEL" + "_" + "SECONDLEVEL_" + "GV_IdeaGrid_ctl01_";

var dd_ACTypeID;
var dd_ACType_ID;
var txt_PartNumber;
var txt_PartNumberID;
var txt_Item;
var txt_ItemID;
var txt_ItemConversionID;
var txt_Qty;
var txt_uom;
var txt_uomID;
var txt_UOMScale;
var txt_DelFlg;
var txt_Packing;
var txt_SerialNoType;
var txt_SerialNoName;
var txt_Rate;


var hid_RowEdit;
var HidSerialType;
var HidSerialFlag;
var HidPOPack;
var HidPOQty;
var Hiddd_ACTypeID;

function fnGetGridElements()
{
    hid_RowEdit = document.getElementById(ctrlBasestr + "hid_RowEdit");
    HidSerialType = document.getElementById(ctrlBasestr + "HidSerialType");
    HidSerialFlag = document.getElementById(ctrlBasestr + "HidSerialFlag");
    HidPOQty = document.getElementById(ctrlBasestr + "HidPOQty");
    HidPOPack = document.getElementById(ctrlBasestr + "HidPOPack");
    Hiddd_ACTypeID = document.getElementById(ctrlBasestr + "Hiddd_ACTypeID");
    
    dd_ACTypeID = document.getElementById(Gridctrlstr + "dd_ACTypeID");
    dd_ACType_ID = document.getElementById(Gridctrlstr + "dd_ACType_ID");
    txt_PartNumber = document.getElementById(Gridctrlstr + "txt_PartNumber_txtsearch");
    txt_PartNumberID = document.getElementById(Gridctrlstr + "txt_PartNumber_id");
    txt_Item = document.getElementById(Gridctrlstr + "txt_Item_txtsearch");
    txtItemId = document.getElementById(Gridctrlstr + "txt_Item_id");
    txt_ItemID = document.getElementById(Gridctrlstr + "txt_ItemID");
    txt_ItemConversionID = document.getElementById(Gridctrlstr + "txt_ItemConversionID");
    txt_Qty = document.getElementById(Gridctrlstr + "txt_Qty");
    txt_Rate = document.getElementById(Gridctrlstr + "txt_Rate");
    txt_uom = document.getElementById(Gridctrlstr + "txt_uom");
    txt_uomID = document.getElementById(Gridctrlstr + "txt_uomID");
    txt_UOMScale = document.getElementById(Gridctrlstr + "txt_UOMScale");
    txt_DelFlg = document.getElementById(Gridctrlstr + "txt_DelFlg");
    txt_Packing = document.getElementById(Gridctrlstr + "txt_Packing");
    txt_SerialNoType = document.getElementById(Gridctrlstr + "txt_SerialNoType");
    txt_SerialNoName = document.getElementById(Gridctrlstr + "txt_SerialNoName");

}

function fnGridValidate() {         
    var strerrmsg = "";
    fnGetGridElements();
    fnElements();
    fnGridBtnCtrl(false, ctrlstr);
    
    if (dd_ACTypeID.value == "-1")
        strerrmsg += "Action Type \n";

    if (trimAll(txt_PartNumberID.value) == "")
        strerrmsg += "PartNumber \n";

    if (trimAll(txt_Item.value) == "")
        strerrmsg += "Item\n";

    if (trimAll(txt_Item.value) != "")
        if (txtItemId.value == "" || txtItemId.value == "0")
            strerrmsg += "Item\n";

    if (trimAll(txt_Qty.value) == "")
          strerrmsg += "Qty\n";

    if (trimAll(txt_Packing.value) == "")
       txt_Packing.value=0; 
//         strerrmsg += "Packing\n";
         
    if (txt_SerialNoType.value == "2" || txt_SerialNoType.value == "3")
        strerrmsg += "Pack or Batch item not allowed\n";      

    if (dd_ACTypeID.value == "1" || dd_ACTypeID.value == "4")
    {
        if (txt_SerialNoType.value != "2" && txt_SerialNoType.value != "3")      
            {       
               if(fnSerialnoFromValidate()==false)
                  {
                     fnGridBtnCtrl(true, ctrlstr);
                     return false;
                  }
             }           
    }   
    
    if (dd_ACTypeID.value == "2" || dd_ACTypeID.value == "3")
    {    
        if (txt_SerialNoType.value != "2" && txt_SerialNoType.value != "3")
           {         
              if(fnSerialnoToValidate()==false)
                {
                  fnGridBtnCtrl(true, ctrlstr);
                  return false;
                }
           }           
    }   
      
     if (strerrmsg != "") {
          alert("Enter Valid Data for.\n" + strerrmsg);
          fnGridBtnCtrl(true, ctrlstr);
          return false;
      }
      else {
          if (txt_Rate.value == "")
             {
              txt_Rate.value = 0;
             } 
          return true;
      }
}


function fnChange(flag) {
    var strerrmsg = "";
    fnGetGridElements();
    fnElements();

    if (flag == 1) {

        txt_PartNumber.value = "";
        txt_PartNumberID.value = "";
        txt_Item.value = "";
        txtItemId.value = "";
        txt_ItemID.value = "";
        txt_ItemConversionID.value = "0";
        txt_Qty.value = "";
        txt_Rate.value = "";
        txt_uom.value = "";
        txt_uomID.value = "";
        txt_UOMScale.value = "";
        txt_DelFlg.value = "0";
        txt_Packing.value = "0";
        txt_SerialNoType.value = "";
        txt_SerialNoName.value = "";
        return true;
    }

    if (flag == 2) {
        if (dd_ACTypeID.value == "-1")
            strerrmsg += "Action Type";
        if (dd_ACTypeID.value != "-1")
            dd_ACType_ID.value = dd_ACTypeID.value;
        if (trimAll(txt_PartNumberID.value) == "")
            strerrmsg += "PartNumber \n";
        if (strerrmsg != "") {
            alert("Enter Valid Data for.\n" + strerrmsg);
            return false;
        }
        if (trimAll(strerrmsg) == "") {
            if (parseFloat(txt_Qty.value) > 0) {
                if ((dd_ACTypeID.value == "1") || (dd_ACTypeID.value == "4")) {
                    strParam = fnconcat("itemID", OleDbTypeInteger, txt_ItemID.value, 1);
                    strParam += fnconcat("Qty", OleDbTypeNumeric, txt_Qty.value, 1);
                    strParam += fnconcat("StockPointID", OleDbTypeInteger, cbo_StockPoint.value, 1);
                    strParam += fnconcat("VoucherID", OleDbTypeBigInt, hidid.value, 0);
                    fnCallWS("Item_ConversionService", strParam, "GetCostPrice", directresultCostPrice)


                    //if (trimAll(hidreateoverride.value) == "1")
                        //txt_Rate.disabled = false;
                    //else
                        //txt_Rate.disabled = true;
                }
                else {
                    if (dd_ACTypeID.value == "2") {
                        txt_Rate.value = 0;
                        txt_Rate.disabled = true;
                    }
                }
            }
            return true
        } 
    } 
}

function fnFormatGrid() {
    var hid_MaxUomScale = document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
    var hid_GridFormat = document.getElementById(masterctrl + "_" + contentholder + "_" + "hid_GridFormat");

    if (trimAll(hid_GridFormat.value) != "") {
        var strData = hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
        fnFormatIdeaGrid(ctrlstr + "GV_IdeaGrid", strData, hid_MaxUomScale.value);
    }

    var hidActiveCtrlColorReQ = document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
    if (hidActiveCtrlColorReQ.value == "1")
        fnload(1);
}



function fnSelectItem(selIndex) {
    
    var strerrmsg = "";

    fnGetGridElements();
    fnElements();
    if (selIndex == "1") {

        if (trimAll(txt_PartNumber.value) == "")
            strerrmsg += "Part Number\n";

        if (strerrmsg != "") {
            alert("Enter Valid Data for.\n" + strerrmsg);
            txt_PartNumber.value = "";
            return false;
        }

        var Itemcode = new Array();
        var strtxt = txt_PartNumber.value;
        Itemcode = strtxt.split(",");
        if (Itemcode.length > 1)
            { 
        txt_PartNumber.value = Itemcode[0];
//        if (Itemcode[2] == txt_PartNumberID.value) {
            var strParam = "";
            strParam = fnconcat("itemCode", OleDbTypeVarChar, Itemcode[0], 0);
            fnCallWS("Item_ConversionService", strParam, "GetItemData", fndirectresult)
//        }
//        else {
//            r = confirm("Selected Part No '" + Itemcode[0] + "' is now available as New Part No '" + Itemcode[3] + "' \nDo you want to switch to New Part No '" + Itemcode[3] + "' \nOK - CANCEL")
//            if (r == true) {
//                var strParam = "";
//                txt_PartNumberID.value = Itemcode[2]
//                txt_PartNumber.value = Itemcode[3];
//                strParam = fnconcat("itemCode", OleDbTypeVarChar, Itemcode[3], 0);
//                fnCallWS("Item_ConversionService", strParam, "GetItemData", fndirectresult)
//            }
//            else {
//                var strParam = "";
//                strParam = fnconcat("itemCode", OleDbTypeVarChar, Itemcode[0], 0);
//                fnCallWS("Item_ConversionService", strParam, "GetItemData", fndirectresult)
//            }

//        }
    }
    }

    if (selIndex == "2") {
        if (trimAll(txt_Item.value) == "")
            strerrmsg += "Item\n";

        if (strerrmsg != "") {
            alert("Enter Valid Data for.\n" + strerrmsg);
            txt_Item.value = "";
            return false;
        }

        var Itemcode = new Array();
        var strtxt = txt_Item.value;
        Itemcode = strtxt.split(",");
        if (Itemcode.length > 1) {
            txt_Item.value = Itemcode[0];

            var strParam = "";
            strParam = fnconcat("itemCode", OleDbTypeVarChar, Itemcode[1], 0);
            fnCallWS("Item_ConversionService", strParam, "GetItemData", fndirectresult)
        }
    }
}


function fndirectresult(result) {
    
    fnGetGridElements();
    var stritemdet = result;
    var stritems = stritemdet.split("^");
    var rateover = document.getElementById(pageCtrlBaseStr + "hidreateoverride");

    if (stritems.length != 0) {
        txt_Item.value = stritems[0];
        txtItemId.value = stritems[1];
        txt_ItemID.value = stritems[1];
        txt_uom.value = stritems[2];
        txt_uomID.value = stritems[3];
        txt_UOMScale.value = stritems[4];
        txt_Packing.value = stritems[5];
        txt_SerialNoType.value = stritems[6];
        HidSerialType.value = stritems[6];
        txt_SerialNoName.value = stritems[7];
        txt_PartNumber.value = stritems[8];
        txt_PartNumberID.value = stritems[1];
    }
}


function fnPacking() {
    fnGetGridElements();
    if (trimAll(txt_Packing.value) == "0")
        txt_Packing.value = "";

    if (trimAll(txt_Packing.value) != "")
        txt_Packing.value = parseInt(txt_Packing.value);

    if (fnIsValidNumber(txt_Packing.value) == false)
        txt_Packing.value = "";
}

function fnSerialnoPopup() {
    fnGetGridElements();
    fnElements();
    var strerrmsg = "";

    if (trimAll(txt_Packing.value) == "0")
        txt_Packing.value = "";
    
    if (trimAll(txt_Packing.value) == "")
        strerrmsg += "Packing \n";

    if (dd_ACTypeID.value == "-1")
        strerrmsg += "Action Type \n";

    if (trimAll(txt_PartNumberID.value) == "")
        strerrmsg += "PartNumber \n";

    if (trimAll(txtItemId.value) == "")
        strerrmsg += "Item \n";

    if (trimAll(txt_Qty.value) == "")
        strerrmsg += "Qty\n";
    
    if (trimAll(txt_SerialNoType.value) == "0")
        strerrmsg += "This Item not valid for Serial No \n";

    if (strerrmsg != "") {
        alert("Enter following details\n" + strerrmsg);
        postBackHiddenField(ctrlBasestr + "hidSerialSessClear");
        return false;
    }
    else {
        HidPOQty.value = txt_Qty.value;
        HidPOPack.value = txt_Packing.value;
        HidItemID.value = txt_ItemID.value;
        //HidPODetailID.value = txt_ItemConversionID.value;
        Hiddd_ACTypeID.value = dd_ACTypeID.value;
        if (dd_ACTypeID.value == "1" || dd_ACTypeID.value == "4") {
            Hid_SNoType.value = "1";
        }
        else if (dd_ACTypeID.value == "2" || dd_ACTypeID.value == "3") {
        Hid_SNoType.value = "0";
        }

        postBackHiddenField(ctrlBasestr + "HidSerialNo");

    }
}
function fnSnoAdd() {
    fnGetGridElements();
    fnElements();
    if (trimAll(Hid_SNoType.value) == "1") {
        var grdSerialNo = document.getElementById(ctrlBasestr + "M_grdSerialNo");
        var strerrmsg = "";
        var txtSerialNoQty = "0.00";
        for (inti = 0; inti <= grdSerialNo.rows.length - 2; inti++) {
            if ((inti + 2) < 10)
                strPrefix = "M_grdSerialNo_ctl0";
            else
                strPrefix = "M_grdSerialNo_ctl";

            txtSerialNo = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_M_txtSerialNo");
            txt_SnoQty = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_M_txtQuantity");
            txtSerialNoQty = parseFloat(txtSerialNoQty) + parseFloat(txt_SnoQty.value);
            txt_SnoHidQuantity = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_M_HidQuantity");
            UsrCtrlSerialNo = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_UsrCtrlSerialNo_txtsearch");
            UsrCtrlSerialNoID = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_UsrCtrlSerialNo_id");

            if ((trimAll(UsrCtrlSerialNoID.value) == "") || (trimAll(UsrCtrlSerialNoID.value) == "0"))
                strerrmsg = strerrmsg + "SerialNo should not be Empty \n";

            if (parseInt(UsrCtrlSerialNoID.value) >= 1)
                if (trimAll(txt_SnoQty.value) == "")
                strerrmsg = strerrmsg + txtSerialNo.value + " - Quantity should not be Empty \n";

            if (parseInt(UsrCtrlSerialNoID.value) >= 1)
                if (txt_SerialNoType.value == "3") {
                if (trimAll(txt_SnoHidQuantity.value) != "" && trimAll(txt_SnoQty.value) != "") {
                    if (parseFloat(txt_SnoQty.value) > parseFloat(txt_SnoHidQuantity.value))
                        strerrmsg = strerrmsg + txtSerialNo.value + " - Quantity should be Less then Batch Quantity (" + txt_SnoHidQuantity.value + ")\n";
                }
            }
        }

        if (strerrmsg != "") {
            alert("Enter Valid Data for \n" + strerrmsg);
            postBackHiddenField(ctrlBasestr + "HidSNoSessionAdd");
            return false;
        }

        txt_Qty.value = parseFloat(txtSerialNoQty);
        txt_Packing.value = grdSerialNo.rows.length - 1
        HidPOPack.value = grdSerialNo.rows.length - 1;
        fnChange();
        HidSerialFlag.value = "1";
        postBackHiddenField(ctrlBasestr + "HidSNoSessionAdd");
    }
    else {
        var grdSerialNo = document.getElementById(ctrlBasestr + "grdSerialNo");
        var strerrmsg = "";
        var txtSerialNoQty = "0.00";

        if (grdSerialNo != null) {
            for (inti = 0; inti <= grdSerialNo.rows.length - 2; inti++) {
                if ((inti + 2) < 10)
                    strPrefix = "grdSerialNo_ctl0";
                else
                    strPrefix = "grdSerialNo_ctl";

                txt_SnoQty = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_txtQuantity");
                txtSerialNo = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_txtSerialNo");
                txtSerialNoQty = parseFloat(txtSerialNoQty) + parseFloat(txt_SnoQty.value);

                if (trimAll(txtSerialNo.value) == "")
                    strerrmsg += "SerialNo should not be Empty \n";

                if (trimAll(txt_SnoQty.value) == "")
                    strerrmsg += "Quantity should not be Empty \n";

                if (txtSerialNo.value == "") {
                    alert("Enter SerialNo details\n" + strerrmsg);
                    return false;
                }

            }

            txt_Qty.value = parseFloat(txtSerialNoQty);
            txt_Packing.value = grdSerialNo.rows.length - 1;
            HidPOPack.value = grdSerialNo.rows.length - 1;
            HidSerialFlag.value = "1";
        }
        if (fnChange(2) == true) {
            HidSerialFlag.value = "1";
            postBackHiddenField(ctrlBasestr + "HidSNoSessionAdd");
        }
        else {
            return false;
        }
    }
}

function fnSnoAfterQty() {
    fnGetGridElements();
    fnElements();
    txt_ModQty.value = HidAllowedPOQty.value;
    txt_Packing.value = HidPackCount.value;
}

function fnSnoAddClear() {
    fnElements();
    pnlSerialNo = document.getElementById(ctrlBasestr + "pnlSerialNo");
    M_pnlSerialNo = document.getElementById(ctrlBasestr + "M_pnlSerialNo");
    if (trimAll(Hid_SNoType.value) == "1")
        M_pnlSerialNo.style.display = "none";
    else
        pnlSerialNo.style.display = "none";

    postBackHiddenField(ctrlBasestr + "HidSNoSessionClear");
}


function fnBatch() {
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


function directresultCostPrice(result) {
    fnGetGridElements();
    fnElements();
    stritemdet = result;
    strSalStock = stritemdet.split(",");
    var strSaleRate = "";
//    var GridBtnAdd = document.getElementById(ctrlstrgrid + "GridView_btnAdd");

    if (parseFloat(txt_Qty.value) > parseFloat(strSalStock[1])) {
        //Nathan 8-Jan-2010
        alert("Qty (" + txt_Qty.value + " ) Should be <= Stock Qty (" + custRound(strSalStock[1], txt_UOMScale.value) + " )");

        //if (trimAll(hidreateoverride.value) == "1")
            //txt_Rate.disabled = false;
        //else
            //txt_Rate.disabled = true;
        return false;
    }
    else {
        txt_Rate.value = custRound(strSalStock[0], RatePrecision);
        //txt_Rate.value = strSalStock[0];
    }

    //if (trimAll(hidreateoverride.value) == "1")
        //txt_Rate.disabled = false;
    //else
        //txt_Rate.disabled = true;
}



function fnSeSNoItemValidation()
{

    fnGetGridElements();
    fnElements();
    var grdSerialNo=document.getElementById(ctrlBasestr+"M_grdSerialNo");
    var cboBillAgainst=document.getElementById(ctrlBasestr+"cboBillAgainst");
    cboStockPoint = document.getElementById(ctrlBasestr + "cboStockPoint");
    for(inti=0;inti<=grdSerialNo.rows.length;inti++)
    {
        if((inti + 2) < 10)
            strPrefix = "M_grdSerialNo_ctl0";
        else
            strPrefix="M_grdSerialNo_ctl";
        
        txtParam=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_webfnparam");
        txtParam.value = "," + txt_ItemID.value + "," + txt_SerialNoType.value + "," + cboStockPoint.value + "," + chkShowAllBatch.checked + "," + document.getElementById(Gridctrlstr + "txt_ItemConversionID").value;
    }
}

function fnSerialNoselected()
{   
    var grdSerialNo=document.getElementById(ctrlBasestr+"M_grdSerialNo");
    var strerrmsg="";
    var txtSerialNo="";
    var HidSerialType = document.getElementById(ctrlBasestr+"HidSerialType");

    for(inti=0;inti<=grdSerialNo.rows.length-1;inti++)
    {
        if((inti + 2) < 10)
            strPrefix = "M_grdSerialNo_ctl0";
        else
            strPrefix="M_grdSerialNo_ctl";

        txtSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_M_txtSerialNo");
        UsrCtrlSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_txtsearch");
        UsrCtrlSerialNoID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_id");
        txtQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_M_txtQuantity");
        txtHidQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_M_HidQuantity");

        txtEHSerialID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtEHSerialID");
        var strQtySplit=UsrCtrlSerialNoID.value;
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
        txtSerialNo.value =UsrCtrlSerialNo.value;
    }
}

function fnSerialNochange() {
}

function fnvalidatepartnumber() {
    fnElements();
    fnGetGridElements();
    if (cbo_StockPoint.value == "-1") {
        txt_PartNumber.value = "";
        alert("Enter Valid Data for.\n Stock Point");
        cbo_StockPoint.focus();
        return false;
    }
    else
        return true;
}

function fnSerialnoFromValidate()
{   
    var strerrmsg1="";
    var txtSerialNoQty="0.00";
    var grdSerialNo=document.getElementById(ctrlBasestr+"M_grdSerialNo");
  
    if(txt_SerialNoType.value!="" && txt_SerialNoType.value!="0")
        if(trimAll(HidSerialFlag.value)!="1")
            strerrmsg1="Serial Number details\n";
    
    if ((grdSerialNo!= null) && (txt_SerialNoType.value!="0"))
    {
        if (parseFloat(txt_Qty.value) != parseFloat(M_HidAllowedPOQty.value))
        {
            strerrmsg1+="Qty must be match with SerialNo Qty\n";
        }
        
        for(inti=0;inti<=grdSerialNo.rows.length-2;inti++)  
        {
            if((inti + 2) < 10)
                strPrefix = "M_grdSerialNo_ctl0";
            else
                strPrefix="M_grdSerialNo_ctl";
                
            txtSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_M_txtSerialNo"); 
            txt_SnoQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_M_txtQuantity");
            UsrCtrlSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_txtsearch");
            UsrCtrlSerialNoID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_id");
            txtSerialNoQty=parseFloat(txtSerialNoQty)+parseFloat(txt_SnoQty.value);
    
            if(trimAll(UsrCtrlSerialNoID.value)=="")
                    strerrmsg1+= "SerialNo should not be Empty \n";
                    
            if(trimAll(txt_SnoQty.value)=="")
                    strerrmsg1+= "Quantity should not be Empty \n";
                    
            if (strerrmsg1 != "")
            {
                alert("Enter Valid Data for \n"+ strerrmsg1);
                return false;
            }
        }
    }
            
    if(trimAll(txt_SerialNoType.value)!="0")
      {
        if(parseFloat(txt_Qty.value) != parseFloat(M_HidAllowedPOQty.value))
           strerrmsg1+="Qty must be match with SerialNo Qty\n";

        if(parseFloat(trimAll(txt_Packing.value))!=parseFloat(trimAll(HidPOPack.value)))
            strerrmsg1+="Pkg must be match with SerialNo Pkg\n"; 

      }    
   
    if(strerrmsg1!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg1);
        return false;
    }
    else
        return true;
        
}

function fnSerialnoToValidate()
{   
    var strerrmsg1="";
    var txtSerialNoQty="0.00";
    var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
  
    if(txt_SerialNoType.value!="" && txt_SerialNoType.value!="0")
        if(trimAll(HidSerialFlag.value)!="1")
            strerrmsg1="Serial Number details\n";

    if ((grdSerialNo!= null) && (txt_SerialNoType.value!="0"))
    {
        if (parseFloat(txt_Qty.value) != parseFloat(HidAllowedPOQty.value))
        {
            strerrmsg1+="Qty must be match with SerialNo Qty\n";
        }
        
        for(inti=0;inti<=grdSerialNo.rows.length-2;inti++)
        {
            if((inti + 2) < 10)
                strPrefix = "grdSerialNo_ctl0";
            else
                strPrefix="grdSerialNo_ctl";
                
            txtSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtSerialNo"); 
            txt_SnoQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtQuantity");
            UsrCtrlSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtSerialNo");
//            UsrCtrlSerialNoID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_id");
            txtSerialNoQty=parseFloat(txtSerialNoQty)+parseFloat(txt_SnoQty.value);
    
//            if(trimAll(UsrCtrlSerialNoID.value)=="")
//                    strerrmsg1+= "SerialNo should not be Empty \n";

            if(trimAll(UsrCtrlSerialNo.value)=="")
                    strerrmsg1+= "SerialNo should not be Empty \n"; 
                    
            if(trimAll(txt_SnoQty.value)=="")
                    strerrmsg1+= "Quantity should not be Empty \n";
                    
            if (strerrmsg1 != "")
            {
                alert("Enter Valid Data for \n"+ strerrmsg1);
                return false;
            }
        }
    }
            
    if(trimAll(txt_SerialNoType.value)!="0")
      {
        if(parseFloat(txt_Qty.value) != parseFloat(HidAllowedPOQty.value))
           strerrmsg1+="Qty must be match with SerialNo Qty\n";

        if(parseFloat(trimAll(txt_Packing.value))!=parseFloat(trimAll(HidPOPack.value)))
            strerrmsg1+="Pkg must be match with SerialNo Pkg\n"; 

      }    
   
    if(strerrmsg1!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg1);
        return false;
    }
    else
        return true;
        
}