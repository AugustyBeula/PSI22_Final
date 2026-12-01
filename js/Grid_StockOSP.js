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
  var lblMsg;
  var txt_ChangeIndex;
  var btnitem;
  var txtUOMScale; 
  var txtuomid;  
  var txtuom; 
  var txtPartnumberid; 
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

  var chkShowAllBatch;
  var grdSerialNo;
  var txt_SerialNoName;
  var hid_RowStatus;

  var btn_item;
  var btn_SerialNo;
 


  function fnGetGridElements()

         {
         
     txtPartnumber = document.getElementById(Gridctrlstr + "txt_PartNumber_txtsearch");
     txtPartnumberid = document.getElementById(Gridctrlstr + "txt_PartNumber_id");
     txtitem = document.getElementById(Gridctrlstr + "txt_Item_txtsearch");
     txtitem_id = document.getElementById(Gridctrlstr + "txt_Item_id");
     txtItemId = document.getElementById(Gridctrlstr + "txt_Itemid");
     txtQty = document.getElementById(Gridctrlstr + "txt_Qty");
     txtuomid = document.getElementById(Gridctrlstr + "txt_uomid");
     txtuom = document.getElementById(Gridctrlstr + "txt_uom");
     txtUOMScale = document.getElementById(Gridctrlstr + "txt_UOMScale");
     btnitem = document.getElementById(Gridctrlstr + "btn_Item");
     txt_ChangeIndex = document.getElementById(ctrlSecondstr + "txtChangeIndex");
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
     txt_Packing = document.getElementById(Gridctrlstr + "txt_Packing");
     txt_SerialNoType = document.getElementById(Gridctrlstr + "txt_SerialNoType");
     HidSerialFlag = document.getElementById(ctrlBasestr + "HidSerialFlag");
     HidAllowedSNQty = document.getElementById(ctrlBasestr + "HidAllowedSNQty");
     hidStkOutSPPack = document.getElementById(ctrlBasestr + "hidStkOutSPPack");
     hid_RowEdit = document.getElementById(ctrlBasestr + "hid_RowEdit");
     hidShowAllItems = document.getElementById(ctrlBasestr + "hidShowAllItems");
     HidItemID = document.getElementById(ctrlBasestr + "HidItemID");
     HidStkInSPDetailID = document.getElementById(ctrlBasestr + "HidStkInSPDetailID");
     HidSNoType = document.getElementById(ctrlBasestr + "HidSNoType");
     HidSerialType = document.getElementById(ctrlBasestr + "HidSerialType");
     HidSISPQty = document.getElementById(ctrlBasestr + "HidSISPQty");
     chkShowAllBatch = document.getElementById(ctrlBasestr + "chkShowAllBatch");
     grdSerialNo = document.getElementById(ctrlBasestr + "grdSerialNo");
     txt_SerialNoName = document.getElementById(Gridctrlstr + "txt_SerialNoName");
     hid_RowStatus = document.getElementById(ctrlBasestr + "hid_RowStatus");

     btn_item = document.getElementById(Gridctrlstr + "btn_Item");
     btn_SerialNo = document.getElementById(Gridctrlstr + "btn_SerialNo");
     HidAllowedSoSPQty = document.getElementById(ctrlBasestr + "HidAllowedSoSPQty");
     HidSOSPPack = document.getElementById(ctrlBasestr + "HidSOSPPack");

     HidPartNumber = document.getElementById(ctrlBasestr + "HidPartNumber");



                  
          }
          
 
         function fnGridValidate()
            {
             
                     var strerrmsg="";
                     fnGetGridElements();
                     fnGridBtnCtrl(false, ctrlstrgrid);
                    
                     if(trimAll(txtPartnumber.value)=="") 
                        strerrmsg+="Part Number\n";
                     
                     if(trimAll(txtPartnumber.value)!="")    
                     if(trimAll(txtPartnumberid.value)=="")
                         strerrmsg+="Part Number\n";
                        
                        
                     if(trimAll(txtitem.value)=="")
                        strerrmsg+="Item\n";
                     
                     if(trimAll(txtitem.value)!="")    
                     if(trimAll(txtitem_id.value)=="")
                         strerrmsg+="Item Name\n"; 
                       
                                               
                    
                        
                     if (trimAll(txt_Packing.value) == "")
                         txt_Packing.value = "0";
                     fnreplacezero(txtQty);

                     if (trimAll(txtQty.value) == "")
                         strerrmsg += "Qty should not be empty\n";

                     if(parseFloat(txtQty.value)==0) 
                         strerrmsg += "Qty must be greater than zero\n";
                     if (txt_SerialNoType.value != "0") {
                         if (trimAll(HidSerialFlag.value) != "1")
                             strerrmsg += "Serial Number details\n";
                     }

                     if ((grdSerialNo != null) && (txt_SerialNoType.value != "0")) {

                         for (inti = 0; inti <= grdSerialNo.rows.length - 2; inti++) {
                             if ((inti + 2) < 10)
                                 strPrefix = "grdSerialNo_ctl0";
                             else
                                 strPrefix = "grdSerialNo_ctl";

                             txtSerialNo = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_txtSerialNo");
                             txt_SnoQty = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_txtQuantity");

                             if (trimAll(txtSerialNo.value) == "")
                                 strerrmsg += "SerialNo should not be Empty \n";

                             if (trimAll(txt_SnoQty.value) == "")
                                 strerrmsg += "Quantity should not be Empty \n";

                             if (strerrmsg != "") {
                                 alert("Enter Valid Data for \n" + strerrmsg);
                                 fnGridBtnCtrl(true, ctrlstrgrid);
                                 return false;
                             }
                         }

                     }

             //umai 28-Nov-2014 avoid pkg changes during insert mode
             //    if(trimAll(hid_RowEdit.value)!="0")
             //    { 
                     if (trimAll(txt_SerialNoType.value) != "0") {
                         if (parseFloat(txtQty.value) != parseFloat(HidAllowedSNQty.value))
                             strerrmsg += "Qty must be match with SerialNo Qty\n";

                         //            if(trimAll(txt_SerialNoType.value)=="2")
                         //            { 
                         if (parseFloat(trimAll(txt_Packing.value)) != parseFloat(trimAll(hidStkOutSPPack.value)))
                             strerrmsg += "Pkg must be match with SerialNo Pkg\n";
                         //            }
                     }



                     
                     fnreplacezero(txtQty);

             
                     if(fnSerialnoValidate()==false)
                         return false;
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            fnGridBtnCtrl(true, ctrlstrgrid);
                            return false;
                        }
                    else
                        fnTruncateDecimal(txtQty);
                    txtQty.value=custRound(txtQty.value,txtUOMScale.value);
                    hid_RowEdit.value = "0";
                    HidAllowedSNQty.value = "";
                        return true;
         }

         function fnSerialnoValidate() {


             
             var strerrmsg1 = "";
             var txtSerialNoQty = "0.00";
             var grdSerialNo = document.getElementById(ctrlBasestr + "grdSerialNo");

             if (txt_SerialNoType.value != "" && txt_SerialNoType.value != "0")
                 if (trimAll(HidSerialFlag.value) != "1")
                     strerrmsg1 = "Serial Number details\n";

             if ((grdSerialNo != null) && (txt_SerialNoType.value != "0")) {
                 if (parseFloat(txtQty.value) != parseFloat(HidAllowedSNQty.value)) {
                     strerrmsg1 += "Qty must be match with SerialNo Qty\n";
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

                     if (trimAll(UsrCtrlSerialNoID.value) == "")
                         strerrmsg1 += "SerialNo should not be Empty \n";

                     if (trimAll(txt_SnoQty.value) == "")
                         strerrmsg1 += "Quantity should not be Empty \n";

                     if (strerrmsg1 != "") {
                         alert("Enter Valid Data for \n" + strerrmsg1);
                         postBackHiddenField(ctrlBasestr + "hidSNoAddClear");
                         return false;
                     }
                 }
             }
             if (strerrmsg1 != "") {
                 alert("Enter Valid Data for.\n" + strerrmsg1);
                 postBackHiddenField(ctrlBasestr + "hidSNoAddClear");
                 return false;
             }
             else
                 return true;
         }
        
        
    function fnChange()
        {
            var strerrmsg="";
            fnGetGridElements();
           
                if(trimAll(txtQty.value)=="") 
                    txtQty.value="";
                if(trimAll(txtQty.value)==0) 
                    strerrmsg+="Qty must be greater than zero\n";  
                else if(parseFloat(txtQty.value)!=0)
                    txtQty.value=custRound(txtQty.value,txtUOMScale.value);
//                    txtQty.focus(); 

                 fnreplacezero(txtQty);
                if(strerrmsg!="")
                    {
                        alert("Enter Valid Data for.\n" +strerrmsg);
                        return false;
                    }
                else
                    {
                        return true;
                    }

        }
        
            
               
                 
            function fnSelectItem(selIndex)
    {
              
                   if(selIndex == 1)
                   {
                    fnGetGridElements();
                    txt_ChangeIndex.value=selIndex;
                    
                    if(trimAll(txtPartnumber.value)=="")
                        {  
                            alert("Enter Part Number");
                            return false;
                        }
                         else
                           {
                            // -- New Part Number Related Ctrl -- //            
                           var Itemcode = new Array();
                           var strtxt=txtPartnumber.value;
                           Itemcode = strtxt.split(",");
                           if (Itemcode.length > 1) {
                               txtPartnumber.value = Itemcode[0];
                               txtitem_id.value = Itemcode[4];
                               if (Itemcode[2] == txtPartnumberid.value) {
                                   var strParam = "";
                                   strParam = fnconcat("itemcode", OleDbTypeVarChar, Itemcode[0], 0);
                                   fnCallWS("StockSOSPService", strParam, "fn_GetItemData", "fn_RetItemDet")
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
                   if(selIndex ==2)
                   {
                    fnGetGridElements();
                    txt_ChangeIndex.value=selIndex;
                    
                    if(trimAll(txtitem.value)=="")
                        {  
                            alert("Enter Item Name");
                            return false;
                        }
                         else
                           {
                            // -- New Part Number Related Ctrl -- //            
                           var Itemcode = new Array();
                           var strtxt=txtitem.value;
                           Itemcode = strtxt.split(",");
                           if (Itemcode.length > 1) {

                           txtitem.value = Itemcode[0];
                           txtPartnumber.value = Itemcode[1];
                           txtPartnumberid.value = txtitem_id.value;
                           
                             var strParam="";
                             strParam =fnconcat("itemcode" , OleDbTypeVarChar  ,Itemcode[1],0);
                             fnCallWS("StockSOSPService",strParam,"fn_GetItemData","fn_RetItemDet")                        
                           }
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
//                      
    
                
                            txtitem.value = stritems[0];
                            txtItemId.value = stritems[1];
                            txtQty.value = stritems[2];
                            txtuom.value = stritems[3];
                            txtuomid.value = stritems[4];
                            txtUOMScale.value = stritems[5];
                            txt_SerialNoType.value = stritems[6];
                            txt_SerialNoName.value = stritems[7];
                            txtQty.value=custRound(txtQty.value,txtUOMScale.value);
                            fnreplacezero(txtQty);
                        
                    }
                    
            }

                
                

      function fnvalidatepartnumber()
      {
     
       return true;
      }
      
      

     function fnclearCtrl()
     {
        fnGetGridElements();
        txtitem.value="";
        txtItemId.value="";
        txtQty.value="";
        txtUOMScale.value="";
        txtuom.value="";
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
            strParam = fnconcat("itemcode", OleDbTypeVarChar, hidOLDPartNumber.value, 0);
            fnCallWS("StockSOSPService", strParam, "fn_GetItemData", "fn_RetItemDet")
        }
        else if (flagIndex == 1) 
        {
        
            txtPartnumberid.value = hidNewItemID.value;
            txtPartnumber.value = hidNewPartNumber.value;
            strParam = fnconcat("itemcode", OleDbTypeVarChar, hidNewPartNumber.value, 0);
            fnCallWS("StockSOSPService", strParam, "fn_GetItemData", "fn_RetItemDet")
            
//            fnCallWS("SearchList", hidNewItemID.value, "fnGetPartno", fndirectresultNew)
            //strParam =fnconcat("itemcode" , OleDbTypeVarChar  ,hidNewPartNumber.value,0);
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
            fnSelectItem();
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

        //    if(trimAll(txt_Packing.value)=="")
        //       strerrmsg+="Packing \n";                    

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
            HidSISPQty.value = "";
            hidStkOutSPPack.value = "";
            HidItemID.value = "";
            HidStkInSPDetailID.value = "";
            HidSISPQty.value = txtQty.value;
            hidStkOutSPPack.value = txt_Packing.value;
            HidItemID.value = txtItemId.value;
            HidPartNumber.value = txtPartnumber.value;
            //HidStkInSPDetailID.value=txt_RQDetailId.value;
            HidSNoType.value = txt_SerialNoType.value;
            HidSerialType.value = txt_SerialNoType.value;
            //if (hid_RowStatus.value != "1") {
            //    window.open("../General/SnoFileUploader.aspx?SessNam=SessStkOutSPSerialNoAry", "#1", "dialogHeight:200px; dialogWidth:300px;" + "edge: Raised; center: Yes;" + "help: No; resizable: No; status: No;");
            //}
            //else {
            //    postBackHiddenField(ctrlBasestr + "HidSerialNo");
            //}
            postBackHiddenField(ctrlBasestr+"HidSerialNo");
            return true;
        }
    }

    function fnSnoAddClear() {

        lblQtyErrMsg = document.getElementById(ctrlBasestr + "lblQtyErrMsg");
        lblQtyErrMsg.value = "";
        pnlSerialNo = document.getElementById(ctrlBasestr + "pnlSerialNo");
        pnlSerialNo.style.display = "none";
        postBackHiddenField(ctrlBasestr + "hidSerialSessClear");
        //postBackHiddenField(ctrlBasestr+"HidSNoSessionClear");
    }

   


    function fnSnoAdd() {

        fnGetGridElements();
        var grdSerialNo = document.getElementById(ctrlBasestr + "grdSerialNo");
        var strerrmsg = "";
        var txtSerialNoQty = "0.00";
        for (inti = 0; inti <= grdSerialNo.rows.length - 2; inti++) {
            if ((inti + 2) < 10)
                strPrefix = "grdSerialNo_ctl0";
            else
                strPrefix = "grdSerialNo_ctl";

            txtSerialNo = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_txtSerialNo");
            txt_SnoQty = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_txtQuantity");
            txtSerialNoQty = parseFloat(txtSerialNoQty) + parseFloat(txt_SnoQty.value);
            txt_SnoHidQuantity = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_HidQuantity");
            UsrCtrlSerialNo = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_UsrCtrlSerialNo_txtsearch");
            UsrCtrlSerialNoID = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_UsrCtrlSerialNo_id");

            if ((trimAll(UsrCtrlSerialNoID.value) == "") || (trimAll(UsrCtrlSerialNoID.value) == "0"))
                strerrmsg = strerrmsg + "Valid SerialNo (or) SerialNo should not be Empty \n";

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
            HidSerialFlag.value = "";
            alert("Enter Valid Data for \n" + strerrmsg);
            UsrCtrlSerialNo = UsrCtrlSerialNo.value;
            UsrCtrlSerialNoID = UsrCtrlSerialNoID.value;
            postBackHiddenField(ctrlBasestr + "HidSNoSessionAdd");
            postBackHiddenField(ctrlBasestr + "hidSNoAddClear");
            return false;
        }

        txtQty.value = txtSerialNoQty;
        txt_Packing.value = grdSerialNo.rows.length - 1
        hidStkOutSPPack.value = grdSerialNo.rows.length - 1;
        fnChange();
        HidSerialFlag.value = "1";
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
            txtParam.value = "," + txtItemId.value + "," + txt_SerialNoType.value + "," + cbo_StockPoint.value + "," + chkShowAllBatch.checked; //txt_RQDetailId.value;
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
            txtEHSerialID = document.getElementById(ctrlBasestr + strPrefix + (inti + 2) + "_txtEHSerialID");
            var strQtySplit = UsrCtrlSerialNoID.value;

            if (strQtySplit != "") {
                var strQty = strQtySplit.split(":");

                if (fnIsValidNumber(strQty[1]) == true) {
                    txtEHSerialID.value = strQty[0];
                    txtQty.value = strQty[1];
                }
            }
            if (parseInt(txtEHSerialID.value) > 0) {
                //UsrCtrlSerialNo.style.background="white";
                UsrCtrlSerialNo.style.color = "black";
            }
            else {
                //UsrCtrlSerialNo.style.background="white";
                UsrCtrlSerialNo.style.color = "red";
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

    function SnoFileUploaderReturn() {

        
        postBackHiddenField(ctrlBasestr + "HidSerialNo");
        return true;
    }