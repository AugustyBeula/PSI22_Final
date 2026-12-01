// JScript File
 
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
  var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
  
  var txtPartnumber;
  var txtItem;
  var txtItemId;
  var txtSMDetailId;
  var txtCurStock;
  var txtuom;
  var txtuomid;
  var lblMsg;
  var txt_Qty;
  var txt_ModQty;
  var txtUOMScale;
  var txtDelFlg;
  var hid_Executiveid;
  var txtPartnumberid;
  var txt_Rate;
  
  var txt_Packing;
  var txt_SerialNoType;
  var hid_RowEdit;
  var HidSerialType;
  var HidSerialFlag;
  var HidPOPack;
  var HidPOQty;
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
  
  
function fnGeneral()
{

}
 
function fnOpenPopUp()
{
    fnElements();
    fnGetGridElements();
 
    var strerrmsg="";
    //            if(trimAll(cbo_StockPoint.value)=="-1")
    //            strerrmsg+="Select Stock Point Name\n";

    if(trimAll(txt_AsOnDate.value)=="")
        strerrmsg+="Enter AsOnDate\n";
          
    //            if(trimAll(cbo_Branch.value)=="-1")
    //            strerrmsg+="Select Branch\n";

    if(trimAll(txt_Date.value)=="")
        strerrmsg+="Enter Valid Stock Modification Date\n";      

    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }

         //window.open("../Search/GN_StockModificationItemSearch.aspx?DtNm=SessStkMod&DetailFieldNm=SMDetailId&chkRQ=1&ModIndex=1&StockPointID=" + cbo_StockPoint.value + "&AsOnDate="+txt_AsOnDate.value + "&itemid="+ txtItemId.value + "&Dt="+txt_Date.value);
         window.open("../Search/GN_StockModificationItemSearch.aspx?DtNm=SessStkMod&DetailFieldNm=SMDetailId&chkRQ=1&ModIndex=1&AsOnDate="+txt_AsOnDate.value + "&itemid="+ txtItemId.value + "&Dt="+txt_Date.value);
}   
     
function fnGetGridElements()
{

    txtPartnumber = document.getElementById(Gridctrlstr + "txt_PartNumber_txtsearch");
    txtPartnumberid = document.getElementById(Gridctrlstr + "txt_PartNumber_id");
    txtItem = document.getElementById(Gridctrlstr + "txt_Item_txtsearch");
    txtItemId = document.getElementById(Gridctrlstr + "txt_Itemid");
    txtSMDetailId = document.getElementById(Gridctrlstr + "txt_SMDetailId");
    txtCurStock = document.getElementById(Gridctrlstr + "txt_CurStock");
    txtuom = document.getElementById(Gridctrlstr + "txt_uom");
    txtuomid = document.getElementById(Gridctrlstr + "txt_uomid");
    txt_Qty = document.getElementById(Gridctrlstr + "txt_Qty");
    txt_ModQty=document.getElementById(Gridctrlstr+"txt_ModQty");
    txtUOMScale = document.getElementById(Gridctrlstr + "txt_UOMScale");
    txtDelFlg = document.getElementById(Gridctrlstr + "txt_DelFlg");
    txt_Rate = document.getElementById(Gridctrlstr + "txt_Rate");
    txt_Packing = document.getElementById(Gridctrlstr + "txt_Packing");
    txt_SerialNoType = document.getElementById(Gridctrlstr + "txt_SerialNoType");
    txt_SerialNoName = document.getElementById(Gridctrlstr + "txt_SerialNoName");
    hid_RowEdit=document.getElementById(ctrlBasestr+"hid_RowEdit");
    HidSerialType=document.getElementById(ctrlBasestr+"HidSerialType");
    HidSerialFlag=document.getElementById(ctrlBasestr+"HidSerialFlag");
    //txt_ReservedStock=document.getElementById(Gridctrlstr+"txt_ReservedStock");
    HidPOQty=document.getElementById(ctrlBasestr+"HidPOQty");
    HidPOPack=document.getElementById(ctrlBasestr+"HidPOPack");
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

}
           
          
function fnGridValidate()
{
    var strerrmsg="";
    fnGetGridElements();
    fnElements();
    fnGridBtnCtrl(false, pageCtrlStr);
    var hidqtyoverride=document.getElementById(ctrlBasestr+"hidqtyoverride");

    if(trimAll(txtPartnumber.value)=="") 
        strerrmsg+="Part Number \n";

    if(trimAll(txtItem.value)=="") 
        strerrmsg+="Item \n";

    if(trimAll(txt_ModQty.value)=="")
        strerrmsg+="ModQty \n";

    if(parseFloat(txt_ModQty.value)==0) 
        strerrmsg+=" Current Stock & ModifyTo can't be same value \n";
        
    if(trimAll(txtPartnumber.value)!="") 
        if(trimAll(txtPartnumberid.value)=="") 
            strerrmsg+="Part Number \n";
                        
    if(txt_SerialNoType.value!="0")
    {
        if(trimAll(HidSerialFlag.value)!="1")
            strerrmsg+="Serial Number details\n";
    }    
    
//     if((txt_Packing.value=="") && (txt_SerialNoType.value!="0"))
//           strerrmsg+="pkg\n"; 
      
//    if(trimAll(hid_RowEdit.value)!="0")
//    { 
        if(trimAll(txt_SerialNoType.value)!="0")
        {
            if(trimAll(Hid_SNoType.value)=="1")
            {
                if(parseFloat(Math.abs(txt_ModQty.value)) != parseFloat(M_HidAllowedPOQty.value))
                strerrmsg+="Qty must be match with SerialNo Qty\n";
            }
            else
            { 
                if(parseFloat(txt_ModQty.value) != parseFloat(HidAllowedPOQty.value))
                strerrmsg+="Qty must be match with SerialNo Qty\n";
            }  

//            if(trimAll(txt_SerialNoType.value)=="2")
//            { 
                if(parseFloat(trimAll(txt_Packing.value))!=parseFloat(trimAll(HidPOPack.value)))
                strerrmsg+="Pkg must be match with SerialNo Pkg\n"; 
//            }
        }
//    } 
//                    if(parseFloat(txt_Qty.value)<parseFloat(txt_ReservedStock.value))
//                        strerrmsg+=("Modify Qty Should be >= Reserved Stock Qty ( " + txt_ReservedStock.value +" )");
        
   
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        fnGridBtnCtrl(true, pageCtrlStr);
        return false;
    }
    else
    {
        HidAllowedPOQty.value ="";        
        //HidSerialFlag.value="";
        return true;
     }
}
        
function fnChange()
{        
    var strerrmsg="";
    fnElements();
    fnGetGridElements();
    txt_Rate.disabled=true;
    if(trimAll(strerrmsg)=="")
    {
        if(trimAll(txtCurStock.value)=="")
            txtCurStock.value="0.00";
        txt_ModQty.value=parseFloat(txt_Qty.value) - parseFloat(txtCurStock.value);
        txt_ModQty.value=custRound(txt_ModQty.value,txtUOMScale.value);
        txt_Qty.value=custRound(txt_Qty.value,txtUOMScale.value);
        txtCurStock.value=custRound(txtCurStock.value,txtUOMScale.value);
        //fnreplacezero(txt_ModQty);
        //fnreplacezero(txtCurStock);
        //fnreplacezero(txt_Qty);
        if(parseFloat(txt_ModQty.value)>0)
            StockModificationService.fn_GetItemRate(txtItemId.value,txt_AsOnDate.value,txtCurStock.value,cbo_StockPoint.value,fn_RetItemRate)
        else
            txt_Rate.value="0.00"

    }

    txt_ModQty.value=custRound(txt_ModQty.value,txtUOMScale.value);
    txt_Qty.value=custRound(txt_Qty.value,txtUOMScale.value);
    txtCurStock.value=custRound(txtCurStock.value,txtUOMScale.value);

    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
        return true;
}
   
 
function fn_RetItemRate(result)
{
    fnGetGridElements();
    if(parseFloat(txtCurStock.value)<=0)
    {
        txt_Rate.disabled=false;
        }
        
    txt_Rate.value=result;
    
//                var stritemdet = result;
//                var stritems = stritemdet.split("^");

//                if (stritems.length !=0)
//                    {
//                      txtItem.value = stritems[0];
//                      txtItemId.value = stritems[1];
//                      txtCurStock.value = stritems[2];
//                      txtuom.value = stritems[3];
//                      txtuomid.value = stritems[4];
//                      txtUOMScale.value = stritems[5];
//                      fnreplacezero(txt_ModQty);
//                        //    fnreplacezero(txtCurStock);
//                      fnreplacezero(txt_Qty);
//                      txtCurStock.value=custRound(txtCurStock.value,txtUOMScale.value);
//                        //       txt_Qty.value=custRound(txt_ModQty.value,txtUOMScale.value);
//                          //     txtCurStock.value=custRound(txt_ModQty.value,txtUOMScale.value);
//                                
// 
// // fnreplacezero(txt_Date);

}
      


function fnSelectItem(selIndex)
{
    fnElements();
    fnGetGridElements();
    //                      if(trimAll(cbo_StockPoint.value)=="-1")
    //                     strerrmsg+="Select Stock Point Name\n";

    if (trimAll(txt_AsOnDate.value) == "")
        strerrmsg += "Enter AsOnDate\n";

    //                    if(trimAll(cbo_Branch.value)=="-1")
    //                    strerrmsg+="Select Branch\n";

    if (trimAll(txt_Date.value) == "")
        strerrmsg += "Enter Valid Stock Modification Date\n";

    //                    if(trimAll(cbo_StockPoint.value)=="-1")
    //                       {  
    //                            alert("Select Stock Point Name");
    //                            return false;
    //                        }

    if (trimAll(txt_AsOnDate.value) == "") {
        alert("Enter AsOnDate");
        return false;
    }

    if (selIndex == 1) {
        // -- New Part Number Related Ctrl -- //            
        var Itemcode = new Array();
        var strtxt = txtPartnumber.value;
        Itemcode = strtxt.split(",");
        if (Itemcode.length > 1) {
            txtPartnumber.value = Itemcode[0];
            if (Itemcode[2] == txtPartnumberid.value) {
                StockModificationService.fn_GetItemData(Itemcode[0], txt_AsOnDate.value, cbo_StockPoint.value, fn_RetItemDet)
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
            // -- New Part Number Related Ctrl -- //   
        }
    }
    if (selIndex == 2) {
        var Itemcode = new Array();
        var strtxt = txtItem.value;
        Itemcode = strtxt.split(",");
        if (Itemcode.length > 1) {
            txtItem.value = Itemcode[0];

            txtPartnumber.value = Itemcode[1];
            txtPartnumberid.value = document.getElementById(Gridctrlstr + "txt_Item_id").value;
            //////        var strParam="";
            //////        strParam =fnconcat("itemCode" , OleDbTypeVarChar,Itemcode[1],1);
            //////        strParam +=fnconcat("CurDate" , OleDbTypeDBDate,txt_Date.value,1);
            ////        fnCallWS("StockSOBService",strParam,"fn_GetItemData",fn_RetItemDet)
            StockModificationService.fn_GetItemData(Itemcode[1], txt_AsOnDate.value, cbo_StockPoint.value, fn_RetItemDet)
        }
    }
}

                    
function fn_RetItemDet(result)
{
    fnGetGridElements();
    var stritemdet = result;
    var stritems = stritemdet.split("^");

    if (stritems.length !=0)
    {
          txtItem.value = stritems[0];
          txtItemId.value = stritems[1];
          txtCurStock.value = stritems[2];
          txtuom.value = stritems[3];
          txtuomid.value = stritems[4];
          txtUOMScale.value = stritems[5];
          txt_SerialNoType.value = stritems[6];
          HidSerialType.value = stritems[6];
          txt_SerialNoName.value=stritems[7];
          //txt_ReservedStock.value=stritems[6];
          fnreplacezero(txt_ModQty);
            //    fnreplacezero(txtCurStock);
          fnreplacezero(txt_Qty);
          txtCurStock.value=custRound(txtCurStock.value,txtUOMScale.value);
            //       txt_Qty.value=custRound(txt_ModQty.value,txtUOMScale.value);
              //     txtCurStock.value=custRound(txt_ModQty.value,txtUOMScale.value);
                    

    // fnreplacezero(txt_Date);
    }
}


function fnFormatGrid()
{
    var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
    var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");

    if(trimAll(hid_GridFormat.value)!="")
    {
        var strData =hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
        fnFormatIdeaGrid(ctrlstr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
    }
    //               var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
    //                if(hidActiveCtrlColorReQ.value=="1")
    fn_SetCtrlColors();
    //    fncolorgrid();
    //  ctrlColor();
    fnload(1);
}
        



  
function fn_ValidatePartno()
{
    fnElements();
    fnGetGridElements();        
    var strerrmsg = "";

    //        if(trimAll(cbo_Branch.value)=="-1") 
    //            strerrmsg+="Branch\n";
        
    //            if(trimAll(cbo_StockPoint.value)=="-1") 
    //            strerrmsg+="StockPoint\n";

    if(trimAll(txt_AsOnDate.value)=="")
        strerrmsg+="AsOnDate\n";

    if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        if(document.getElementById(ctrlBasestr+"ExecutiveSearch_id").value == "")
        {
            document.getElementById(ctrlBasestr+"ExecutiveSearch_txtsearch").focus();
        }
        return false;
    }
    else
    {       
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

    if(fnIsValidNumber(txt_Packing.value)==false)
        txt_Packing.value=""; 
}
     
function fnSerialnoPopup()
{
    fnGetGridElements();
    fnElements();
    var strerrmsg = "";

    if(trimAll(txt_Packing.value)=="0")
        txt_Packing.value="";

    if(trimAll(txt_ModQty.value)=="0")
        txt_ModQty.value="";

    if(trimAll(txtPartnumberid.value)=="")
        strerrmsg+="Part Number\n";

    if(trimAll(txt_ModQty.value)=="")
        strerrmsg+="Quantity \n";                   

    if(trimAll(txt_Packing.value)=="")
        strerrmsg+="Packing \n";                   

    if(trimAll(txt_SerialNoType.value)=="0")
        strerrmsg+="This Item not valid for Serial No \n";

    if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        postBackHiddenField(ctrlBasestr+"hidSerialSessClear");
        return false;
    }
    else
    {
        HidPOQty.value=txt_ModQty.value;
        HidPOPack.value=txt_Packing.value;
//        HidPOScale.value=txtUOMScale.value;
        HidPartNumber.value="";
        HidItemID.value=txtItemId.value;
        HidPartNumber.value=txtPartnumber.value;
        HidPODetailID.value=txtSMDetailId.value;
        if(parseFloat(txt_ModQty.value)<0)
          Hid_SNoType.value="1";
        else
          Hid_SNoType.value="0";  
         
        postBackHiddenField(ctrlBasestr+"HidSerialNo");
                
    }
}
function fnSnoAdd()
{
    fnGetGridElements();
    fnElements();
    if(trimAll(Hid_SNoType.value)=="1")
    {
        var grdSerialNo=document.getElementById(ctrlBasestr+"M_grdSerialNo");
        var strerrmsg="";
        var txtSerialNoQty="0.00";
        for(inti=0;inti<=grdSerialNo.rows.length-2;inti++)
        {
            if((inti + 2) < 10)
                strPrefix = "M_grdSerialNo_ctl0";
            else
                strPrefix="M_grdSerialNo_ctl";

            txtSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_M_txtSerialNo"); 
            txt_SnoQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_M_txtQuantity");
            txtSerialNoQty=parseFloat(txtSerialNoQty)+parseFloat(txt_SnoQty.value);
            txt_SnoHidQuantity=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_M_HidQuantity");
            UsrCtrlSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_txtsearch");
            UsrCtrlSerialNoID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_id");

            if((trimAll(UsrCtrlSerialNoID.value)=="") || (trimAll(UsrCtrlSerialNoID.value)=="0"))
            strerrmsg= strerrmsg + "SerialNo should not be Empty \n";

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
            alert("Enter Valid Data for \n"+ strerrmsg);
            postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd");
            return false;
        }
        
        txt_Qty.value = parseFloat(txtCurStock.value) - parseFloat(txtSerialNoQty);
        txt_Packing.value = grdSerialNo.rows.length -1
        HidPOPack.value=grdSerialNo.rows.length -1; 
        fnChange();
        HidSerialFlag.value="1";
        postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd"); 
    }
    else
    {   
        var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
        var strerrmsg="";
        var txtSerialNoQty="0.00";
                     
        if (grdSerialNo != null)
        {
            for(inti=0;inti<=grdSerialNo.rows.length-2;inti++)
            {
                if((inti + 2) < 10)
                    strPrefix = "grdSerialNo_ctl0";
                else
                    strPrefix="grdSerialNo_ctl";

                txt_SnoQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtQuantity");
                txtSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtSerialNo");
                txtSerialNoQty=parseFloat(txtSerialNoQty)+parseFloat(txt_SnoQty.value);
                
                if(trimAll(txtSerialNo.value)=="")
                        strerrmsg+= "SerialNo should not be Empty \n";
                        
                if(trimAll(txt_SnoQty.value)=="")
                        strerrmsg+= "Quantity should not be Empty \n";
                
                if (txtSerialNo.value =="")
                {
                    alert("Enter SerialNo details\n" + strerrmsg);
                    return false;
                }
                    
            }
            
            txt_Qty.value = parseFloat(txtCurStock.value) + parseFloat(txtSerialNoQty);
            txt_Packing.value = grdSerialNo.rows.length -1; 
            HidPOPack.value=grdSerialNo.rows.length -1;
            HidSerialFlag.value="1";
        }
        if(fnChange(2)==true)
        {
            HidSerialFlag.value="1";
            postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd"); 
        }
        else
        {
            return false;
        }
    } 
}
    
function fnSnoAfterQty()
{
    fnGetGridElements();
    fnElements();
    txt_ModQty.value=HidAllowedPOQty.value;
    txt_Packing.value=HidPackCount.value;
}

function fnSnoAddClear()
{
   fnElements();
    pnlSerialNo=document.getElementById(ctrlBasestr+"pnlSerialNo");
    M_pnlSerialNo=document.getElementById(ctrlBasestr+"M_pnlSerialNo");
    if(trimAll(Hid_SNoType.value)=="1")
       M_pnlSerialNo.style.display="none";
    else  
       pnlSerialNo.style.display="none";
       
   postBackHiddenField(ctrlBasestr+"HidSNoSessionClear");
}

function fnBatch()
{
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

function fnSeSNoItemValidation()
{

    fnGetGridElements();
    fnElements();
    var grdSerialNo=document.getElementById(ctrlBasestr+"M_grdSerialNo");
    var cboBillAgainst=document.getElementById(ctrlBasestr+"cboBillAgainst");
    cboStockPoint=document.getElementById(ctrlBasestr+"cboStockPoint");
    for(inti=0;inti<=grdSerialNo.rows.length;inti++)
    {
        if((inti + 2) < 10)
            strPrefix = "M_grdSerialNo_ctl0";
        else
            strPrefix="M_grdSerialNo_ctl";
        
        txtParam=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_webfnparam");
        txtParam.value =","+txtItemId.value + "," + txt_SerialNoType.value + "," + cboStockPoint.value + "," + chkShowAllBatch.checked + "," + document.getElementById(Gridctrlstr+"txt_SMDetailId").value;
//////        txtParam.value =","+txtItemId.value + "," + txt_SerialNoType.value + "," + cboStockPoint.value;        
////        txtParam.value =","+txtItemId.value + "," + txt_SerialNoType.value + "," + DDL_NOID.value + "," + cboBillAgainst.value;
    }
//            fnCallWSParam("SearchList",txtItemId.value,"GetSerialNoItemID","fnSerialNo")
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
    
function fnSerialNochange()
{
//    var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
//    var strerrmsg="";
//    var txtSerialNo="";

//    for(inti=0;inti<=grdSerialNo.rows.length;inti++)
//    {
//    if((inti + 1) < 10)
//    strPrefix = "grdSerialNo_ctl0";
//    else
//    strPrefix="grdSerialNo_ctl";
//    
//    txtSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtSerialNo");
//    UsrCtrlSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_txtsearch");
//    UsrCtrlSerialNoID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_id");
//    txtQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtQuantity");
//    var strQtySplit=UsrCtrlSerialNoID.value;
//    var strQty=strQtySplit.split(":");
//    txtQty.value=strQty[1];
//    txtSerialNo.value =UsrCtrlSerialNo.value;
//    }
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
         StockModificationService.fn_GetItemData(hidOLDPartNumber.value,txt_AsOnDate.value,cbo_StockPoint.value,fn_RetItemDet)
    }
    else if (flagIndex == 1)
     {
        txtPartnumberid.value = hidNewItemID.value;
        txtPartnumber.value = hidNewPartNumber.value;
        fnCallWS("SearchList", hidNewItemID.value, "fnGetPartno", fndirectresultNew)
        //StockModificationService.fn_GetItemData(hidNewPartNumber.value,txt_AsOnDate.value,cbo_StockPoint.value,fn_RetItemDet)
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
