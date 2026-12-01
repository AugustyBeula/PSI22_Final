// JScript File
var masterctrl = "IdeatecTransaction";
    var contentholder="ContentPlaceHolder1";
    var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
    var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
    var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
    var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
    var ctrlhstr =masterctrl+"_" + contentholder +"_"+"THIRDLEVEL"+"_"+"HiddenSecondLevel";
        var txtPartnumber;
        var txtPartnumberID;
//        var txtItem;
        var txtItemId;
        var txtRate;
        var txtQty;
        var txtAmount;
        var txtuom;
        var txtuomid;
        var lblMsg;
        var txtUOMScale;
        var txt_CR;
        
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
  
    var txt_Service;
    var txt_Item;
    var txt_ItemID;
    
    var txt_FixedRate;
    var txt_IDisPer;
    var txt_CDisPer;
    var txt_Description;


    var txtQuotationNo;
    var txtQuotationID;
    var txtItemCode;
    var txtItemCodeID;
    var txt_ID;
    var txt_Item_DetailId_Id;
    var btnConsolidate;
    var txt_ConsolidateButton;
    
        function fnOpenPopUp()
        {
            var strerrmsg="";
            
//            if(fnRestrictSplChars()==false)
//                return false;
                
            fnElements();
            
            if(trimAll(txt_CustomerID.value)=="") 
                strerrmsg+="Customer Name \n"; 
                
            if(trimAll(txt_Date.value)=="") 
                strerrmsg+="Date \n";
            
             if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
                return false;
            }
            window.open("../Search/GN_SOItemSearch.aspx?DtNm=SessSO&DetailFieldNm=SODetailId&chkRQ=1&ModIndex=1&customerid=" + txt_CustomerID.value +"&Dt="+txt_Date.value);
            return true;
        }
     
        function fnGetGridElements()
        {
            txtPartnumber = document.getElementById(Gridctrlstr + "txt_PartNumber_txtsearch");
            txtPartnumberID=document.getElementById(Gridctrlstr+"txt_PartNumber_id");
            txt_Item=document.getElementById(Gridctrlstr+"txt_Item_txtsearch");
            txt_ItemID=document.getElementById(Gridctrlstr+"txt_Item_id");
//            txtItem=document.getElementById(Gridctrlstr+"txt_Item");
            txtItemId = document.getElementById(Gridctrlstr + "txt_Itemid");
            txtRate=document.getElementById(Gridctrlstr+"txt_Rate");
            txtQty=document.getElementById(Gridctrlstr+"txt_Qty");
            txtuom=document.getElementById(Gridctrlstr+"txt_uom");
            txtuomid=document.getElementById(Gridctrlstr+"txt_uomid");
            txtAmount=document.getElementById(Gridctrlstr+"txt_Amount");
            txtUOMScale=document.getElementById(Gridctrlstr+"txt_UOMScale");
            txt_CR=document.getElementById(Gridctrlstr+"txt_CR");
            gv_ID=document.getElementById(ctrlstr+"GV_IdeaGrid");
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
           
           txt_Service = document.getElementById(Gridctrlstr+"txt_Service");  
           
           txt_FixedRate = document.getElementById(Gridctrlstr+"txt_FixedRate");  
           txt_IDisPer = document.getElementById(Gridctrlstr+"txt_IDisPer");  
           txt_CDisPer = document.getElementById(Gridctrlstr+"txt_CDisPer");
           txt_Description = document.getElementById(Gridctrlstr + "txt_Description");

           txtQuotationNo = document.getElementById(Gridctrlstr + "DDL_NO_txtsearch");
           txtQuotationID = document.getElementById(Gridctrlstr + "DDL_NO_id");
           txtItemCode = document.getElementById(Gridctrlstr + "DDL_PartNumber_txtsearch");
           txtItemCodeID = document.getElementById(Gridctrlstr + "DDL_PartNumber_id");
           txt_ID = document.getElementById(Gridctrlstr + "txt_ID");
           txt_Item_DetailId_Id = document.getElementById(Gridctrlstr + "txt_Item_DetailId_Id");
           btnConsolidate = document.getElementById(Gridctrlstr + "btnConsolidate");
           txt_SODetailId = document.getElementById(Gridctrlstr + "txt_SODetailId");
           pnlConsolidateItems = document.getElementById(pageCtrlBaseStr + "pnlConsolidateItems");
           txt_Consolidate = document.getElementById(Gridctrlstr + "txt_Consolidate");
           txt_ConsolidateButton = document.getElementById(Gridctrlstr + "txt_ConsolidateButton");
           txt_Taxid = document.getElementById(Gridctrlstr + "txt_Taxid");
           txt_AmountVat = document.getElementById(Gridctrlstr + "txt_AmountVat");
        }
        
        function fnGridValidate()
        {
            
            var strerrmsg="";
            
//            if(fnRestrictSplChars()==false)
//                return false;
                
            fnGetGridElements();
            fnElements();
            fnGridBtnCtrl(false, pageCtrlStr);
            fnPGetGridElements();

            if (cmbAgainst.value == "1") {
                if (trimAll(txtPartnumberID.value) == "")
                    strerrmsg += "Part Number\n";
            }
            else {
                if (trimAll(txtQuotationID.value) == "")
                    strerrmsg += "No\n";
                if (trimAll(txtItemCodeID.value) == "")
                    strerrmsg += "Part Number\n";
            }

//            if(trimAll(txtPartnumberID.value)=="") 
//                strerrmsg+="Part Number\n";
                
            if(trimAll(txt_ItemID.value)=="") 
                strerrmsg+="Item\n";
                
                var tc=txt_Description.value.length;
                if(tc>1000)
                strerrmsg+="Item Describtion length with in 1000 Characters\n";    
                
//            if(parseFloat(txtRate.value)<=0)
//                txtRate.value="";
//                
//            if(fnIsValidNumber(txtRate.value)==false)
//                txtRate.value="";
//                            
//            if(trimAll(txtRate.value)=="") 
//                strerrmsg+="Rate Should be Greater than Zero \n";
                
            if(parseFloat(txt_FixedRate.value)<=0)
                txt_FixedRate.value="";
                
            if(fnIsValidNumber(txt_FixedRate.value)==false)
                txt_FixedRate.value="";
                            
            if(trimAll(txt_FixedRate.value)=="") 
                strerrmsg+="FixedRate Should be Greater than Zero \n";    
                
            if(parseFloat(txt_IDisPer.value)>0 && parseFloat(txt_CDisPer.value)>0)
                strerrmsg+="Any One Discount \n";
                
            if(parseFloat(txt_IDisPer.value)>99.99)
                strerrmsg+="Item Discount Should be 99.99\n";
            
            if(parseFloat(txt_CDisPer.value)>99.99)
                strerrmsg+="Customer Discount Should be 99.99\n";    
                
            if(fnIsValidNumber(txtQty.value)==false)
                txtQty.value="";
                
            if(trimAll(txtQty.value)=="") 
                strerrmsg+="Qty must be greater than zero \n";
                
            if(fnIsValidNumber(txtAmount.value)==false)
                txtAmount.value = "";

            if (trimAll(txt_Taxid.value) == "")
                strerrmsg += "Tax\n";
                
            if(trimAll(txtAmount.value)=="") 
                strerrmsg+="Amount\n";
               
            if (hidConsolidateItem.value == "1")
            if (gv_IDP.rows.length <= 1 || gv_IDP == null)
                strerrmsg += "This item is consolidate item\n";
            
            //if ((trimAll(txtPItemId.value) != "") || trimAll(txtPItemId.value) != "0")
            //    strerrmsg += "Update the Consolidate Item Grid Details\n";

            if (trimAll(txtPItemId.value) == "" || trimAll(txtPItemId.value) == "0")
            {
            }
            else
            {
                strerrmsg += "Update the Consolidate Item Grid Details\n";
            }

            if (pnlConsolidateItems.style.display == "table-cell")
                strerrmsg += "Close Consolidate Item Popup\n"
            
            var AddFlag = "";
            if (hidConsolidateItem.value == "1")
            {
                if ((gv_IDP != null)) {
                    if (gv_IDP.rows.length > 1)
                        for (i = 1; i <= gv_IDP.rows.length - 1; i++) {
                            if ((gv_IDP.rows[i].cells[6].innerHTML != "&nbsp;") && (gv_IDP.rows[i].cells[5].innerHTML != "&nbsp;"))
                                if ((txt_ItemID.value == gv_IDP.rows[i].cells[6].innerHTML) && (txt_Item_DetailId_Id.value == gv_IDP.rows[i].cells[5].innerHTML))
                                {
                                }
                                else
                                {
                                    AddFlag = "1";
                                }  
                        }

                    if (AddFlag == "1")
                        strerrmsg += "This item is consolidate item\n"
                }
            }

//            if(trimAll(txtRate.value)=="") 
//                txtRate.value=0;
//                
//            if(trimAll(txtQty.value)=="") 
//                txtQty.value=0;
                
//            if(parseFloat(txtRate.value)==0) 
//                strerrmsg+="Rate Should be Greater than Zero\n";
//                
//            if(parseFloat(txtQty.value)==0) 
            //                strerrmsg+="Qty must be greater than zero\n";

            if (txt_Item_DetailId_Id.value == "")
                txt_Item_DetailId_Id.value = 0;

            if (txtQuotationID.value == "")
                txtQuotationID.value = 0;

            if (txtQuotationNo.value == "")
                txtQuotationNo.value = 0;
                
            if(strerrmsg!="")
            {
                fnreplacezero(txt_FixedRate);
                fnreplacezero(txtRate);
                fnreplacezero(txtAmount);
                
                if(fnIsValidNumber(txtQty.value)==false)
                    txtQty.value="";
                
                if(fnIsValidNumber(txt_FixedRate.value)==false)
                    txt_FixedRate.value="";
                
                if(fnIsValidNumber(txtRate.value)==false)
                    txtRate.value="";
                
                if(fnIsValidNumber(txtAmount.value)==false)
                    txtAmount.value="";
                    
                alert("Enter Valid Data for.\n" +strerrmsg);
                fnGridBtnCtrl(true, pageCtrlStr);
                return false;
            }
            else
            {
                fnreplacezero(txt_FixedRate);
                fnreplacezero(txtRate);
                fnreplacezero(txtAmount);
                fnreplacezero(txtQty);
                
                
                if(fnIsValidNumber(txtQty.value)==false)
                    txtQty.value="";
                
                if(fnIsValidNumber(txt_FixedRate.value)==false)
                    txt_FixedRate.value="";
                
                if(fnIsValidNumber(txtRate.value)==false)
                    txtRate.value="";
                
                if(fnIsValidNumber(txtAmount.value)==false)
                    txtAmount.value="";
                return true;
            }
        }
        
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
                    txt_CR.value="4";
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
                
                if(trimAll(txtQty.value)=="0") 
                     strerrmsg+="Qty Should be Greater than 0 \n";
                
                if(strerrmsg!="")
                {
//                    txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
                    txtAmount.value =parseFloat(txt_FixedRate.value) * parseFloat(txtQty.value);
                    fnreplacezero(txt_FixedRate);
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
                    txt_FixedRate.value=custRound(txt_FixedRate.value,RatePrecision);
                    var salerate =(parseFloat(txt_FixedRate.value) - ((parseFloat(txt_FixedRate.value)/100) * parseFloat(txt_IDisPer.value))- ((parseFloat(txt_FixedRate.value)/100) * parseFloat(txt_CDisPer.value)))
                    txtRate.value=salerate; 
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
            if(flag=="3")
            {
                if(fnIsValidNumber(txtRate.value)==false)
                    txtRate.value="";
                
                if(trimAll(txt_FixedRate.value)=="") 
                     strerrmsg+="FixedRate Should be Greater than 0 \n";
                     
                fnTruncateDecimal(txt_IDisPer);
                fnTruncateDecimal(txt_CDisPer); 
                fnTruncateDecimal(txt_FixedRate);    
                
                if(strerrmsg!="")
                {   
                    //txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
                    fnreplacezero(txt_FixedRate);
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
                    txt_CR.value="4";
                    txt_FixedRate.value=custRound(txt_FixedRate.value,RatePrecision);
                    var salerate =(parseFloat(txt_FixedRate.value) - ((parseFloat(txt_FixedRate.value)/100) * parseFloat(txt_IDisPer.value))- ((parseFloat(txt_FixedRate.value)/100) * parseFloat(txt_CDisPer.value)));                                        
                    txtRate.value=salerate;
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
            if(flag=="4")
            {
                if(fnIsValidNumber(txtRate.value)==false)
                    txtRate.value="";
                
                if(trimAll(txt_FixedRate.value)=="") 
                     strerrmsg+="FixedRate Should be Greater than 0 \n";
                     
                fnTruncateDecimal(txt_IDisPer);
                fnTruncateDecimal(txt_CDisPer); 
                fnTruncateDecimal(txt_FixedRate);    
                
                if(strerrmsg!="")
                {   
                    //txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
                    fnreplacezero(txt_FixedRate);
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
                    txt_FixedRate.value=custRound(txt_FixedRate.value,RatePrecision);
                    var salerate =(parseFloat(txt_FixedRate.value) - ((parseFloat(txt_FixedRate.value)/100) * parseFloat(txt_IDisPer.value))- ((parseFloat(txt_FixedRate.value)/100) * parseFloat(txt_CDisPer.value)))
                    txtRate.value = salerate;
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
        
        function fnSelectItem(selIndex)
        {
            
                var strerrmsg="";
            fnGetGridElements();
            fnElements();
            //txt_ChangeIndex.value=selIndex;
            if(selIndex==1)
            {
                if(trimAll(txt_Date.value)=="")
                    strerrmsg+="Date \n"; 
                    
                if(trimAll(txt_CustomerID.value)=="") 
                    strerrmsg+="Customer Name\n"; 
                    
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
                        strParam += fnconcat("CustomerID", OleDbTypeInteger, txt_CustomerID.value, 1);
                        fnCallWS("SalesOrderService", strParam, "GetItemData", fndirectresult)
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
        if(selIndex==2)
        {
        if(trimAll(txt_Date.value)=="")
            strerrmsg+="Date \n"; 
            
        if(trimAll(txt_CustomerID.value)=="") 
            strerrmsg+="Customer Name\n";
        if (txtQuotationNo.value == "")
            strerrmsg += "No\n"; 
       
        if(strerrmsg!="")
        {
            alert("Enter Valid Data for.\n" +strerrmsg);
            txtPartnumber.value="";
            return false;
        }
//        var Itemcode = new Array();
//        var strtxt=txt_Item.value;
//        Itemcode = strtxt.split(",");
//        txt_Item.value=Itemcode[0];
//        txtPartnumber.value = Itemcode[1];
//        txtPartnumberID.value = document.getElementById(Gridctrlstr+"txt_Item_id").value;       
//        var strParam="";
//        strParam =fnconcat("itemCode" , OleDbTypeVarChar  ,Itemcode[1],1);
//        strParam +=fnconcat("CurDate" , OleDbTypeDBDate  ,txt_Date.value,1);
//        strParam +=fnconcat("CustomerID" , OleDbTypeInteger  ,txt_CustomerID.value,1);
//        fnCallWS("SalesOrderService",strParam,"GetItemData",fndirectresult)
//    }
//        }

else
                    {
                     var QuotationNo = new Array();
                     var strtxt=txtQuotationNo.value;
                     QuotationNo = strtxt.split(",");
                
                     txt_ID.value = txtQuotationID.value;
                     txtQuotation=QuotationNo(0);
                     return true;
                    }   
               }

               else if (selIndex == 3) {
                   var strerrmsg = "";
                   if (trimAll(txt_CustomerID.value) == "")
                       strerrmsg = "Customer Name\n";
                   if (txtQuotationNo.value == "")
                       strerrmsg += "No\n";
                   if (txtItemCodeID.value == "")
                       strerrmsg += "Part Number\n";

                   if (strerrmsg != "") {
                       alert("Enter Valid Data for.\n" + strerrmsg);
                       txtItemCode.value = "";
                       return false;
                   }
                   else {
                       var Itemcode = new Array();
                       var strtxt = txtItemCode.value;
                       Itemcode = strtxt.split(",");
                       txtItemCode.value = Itemcode[0];
                       txt_Item_DetailId_Id.value = txtItemCodeID.value;
                       //                     if (Itemcode[2] == txtItemCodeID.value)
                       //                        {
                       var strParam = "";
                       strParam = fnconcat("itemCode", OleDbTypeVarChar, Itemcode[0], 1);
                       strParam += fnconcat("CurDate", OleDbTypeDBDate, txt_Date.value, 1);
                       strParam += fnconcat("CustomerID", OleDbTypeInteger, txt_CustomerID.value, 1);
                       strParam += fnconcat("ProformaInvoiceDetailID", OleDbTypeInteger, txt_Item_DetailId_Id.value, 1);
                       strParam += fnconcat("CurrentSaleOrderID", OleDbTypeInteger, hid_so.value, 1);
                       fnCallWS("SalesOrderService", strParam, "GetItemDetails", fndirectresult)
                       //                         }
                       //                    else 
                       //                        {
                       //                          pnlPartNumber.style.display = "block";
                       //                          lblItems.innerText = "Selected Part No '" + Itemcode[0] + "' is now available as New Part No '" + Itemcode[3] + "' \nIf you want to switch to New Part No'" + Itemcode[3] + "' \nPress OK"

                       //                          hidNewItemID.value = Itemcode[2];
                       //                          hidNewPartNumber.value = Itemcode[3];
                       //                          hidOLDItemID.value = txtPartnumberID.value;
                       //                          hidOLDPartNumber.value = Itemcode[0];
                       //                          if(hidStockFlag.value=="1")
                       //                            {
                       //                              btnCancel.style.display = "none";
                       //                              btnOk.style.display = "none";
                       //                              strParam = txtPartnumberID.value + ',' + Itemcode[2];
                       //                              SearchList.fn_GetItemStock(strParam, fnReturnItemStock);
                       //                            }
                       //                         }
                   }
               }
               
                                     if(selIndex==4)
                         {
 
 
                                         if (trimAll(txt_ItemID.value) == "") {
                                             alert("Enter Item");
                                         }
                                         else {
                                             // -- New Part Number Related Ctrl -- //            

                                             //                            if (Itemcode[2] == txt_ItemID.value)
                                             //                             {

                                             var Itemcode = new Array();
                                             var strtxt = txt_Item.value;
                                             Itemcode = strtxt.split(",");
                                             if (Itemcode.length > 1) {
                                                 txt_Item.value = Itemcode[0];
                                                 var strParam = "";
                                                 if (cmbAgainst.value == 1) {
                                                     strParam = fnconcat("itemcode", OleDbTypeVarChar, Itemcode[1], 1);
                                                     strParam += fnconcat("Date", OleDbTypeDBDate, txt_Date.value, 1);
                                                     strParam += fnconcat("CustomerID", OleDbTypeInteger, txt_CustomerID.value, 1);
                                                     fnCallWS("SalesOrderService", strParam, "GetItemData", fndirectresult)
                                                 }
                                                 else {
                                                     txt_Item_DetailId_Id.value = txt_ItemID.value;
                                                     strParam = fnconcat("itemCode", OleDbTypeVarChar, Itemcode[0], 1);
                                                     strParam += fnconcat("CurDate", OleDbTypeDBDate, txt_Date.value, 1);
                                                     strParam += fnconcat("CustomerID", OleDbTypeInteger, txt_CustomerID.value, 1);
                                                     strParam += fnconcat("ProformaInvoiceDetailID", OleDbTypeInteger, txt_Item_DetailId_Id.value, 1);
                                                     strParam += fnconcat("CurrentSaleOrderID", OleDbTypeInteger, hid_so.value, 1);
                                                     fnCallWS("SalesOrderService", strParam, "GetItemDetails", fndirectresult)

                                                 }
                                                 //                            }

                                             }
                                         }
                      } 
               
           }
        
        function fndirectresult(result)
        {
            
                fnElements();
                fnGetGridElements();
                var stritemdet = result;
                var stritems = stritemdet.split("^");
                var rateover = document.getElementById(pageCtrlBaseStr+"hidreateoverride"); 
                
                if (stritems.length !=0)
                {
                        
                        if(rateover.value=="0")
                        {       
                            txt_FixedRate.disabled=true;
                            txt_FixedRate.className="txtbox_bold";
                        }
                        else
                        {
                            txt_FixedRate.disabled=false;
                            txt_FixedRate.className="txtbox";
                        }
                        fnTruncateDecimal(txt_FixedRate); 
                        fnTruncateDecimal(txtRate);
//                        txtItem.value = stritems[0];
                        txt_Item.value = stritems[0];
                        txt_ItemID.value = stritems[1];
                        
                        txtItemId.value = stritems[1];
                        //txtRate.value=stritems[2];
                        txt_FixedRate.value=custRound(stritems[2],RatePrecision);
                        txtRate.value=custRound(stritems[2],RatePrecision);
                        txtuom.value = stritems[3];
                        txtuomid.value = stritems[4];
                        txtUOMScale.value = stritems[5];
                        txt_CR.value=stritems[6];
                        txt_Service.value = stritems[7];

                        if (cmbAgainst.value == "1") {
                            txt_CDisPer.value = stritems[8];
                            txt_IDisPer.value = stritems[9];
                            txt_Description.value = stritems[10];
                            txtPartnumber.value = stritems[11];
                            txtPartnumberID.value = stritems[1];
                        }
                        else {
                             txt_CDisPer.value = stritems[9];
                             txt_IDisPer.value = stritems[10];
                             txt_Description.value = stritems[11];
                             txtItemCode.value = stritems[12];
                             txtItemCodeID.value = stritems[1];
                        }
                        
                        if (cmbAgainst.value == "2") {
                            txtQty.value = stritems[8];
                            if (txtRate.value > 0) {
//                                txtAmount.value = parseFloat(txtRate.value) * parseFloat(txtQty.value);
                                //                                txtAmount.value = custRound(txtAmount.value, RatePrecision);

                                var salerate = (parseFloat(txt_FixedRate.value) - ((parseFloat(txt_FixedRate.value) / 100) * parseFloat(txt_IDisPer.value)) - ((parseFloat(txt_FixedRate.value) / 100) * parseFloat(txt_CDisPer.value)))
                                txtRate.value = parseFloat(salerate);
                                txtAmount.value = parseFloat(salerate) * parseFloat(txtQty.value);
                                txtAmount.value = custRound(txtAmount.value, RatePrecision);
                            }
                        }
                        
                        if(stritems[7] == 1)
                        {
                      // txtQty.value=1;
                      //  txtQty.disabled=true;
                        if(txtRate.value > "0")
                        {
//                        txtAmount.value=parseFloat(txtRate.value) * parseFloat(txtQty.value);
                          var salerate =(parseFloat(txt_FixedRate.value) - ((parseFloat(txt_FixedRate.value)/100) * parseFloat(txt_IDisPer.value))- ((parseFloat(txt_FixedRate.value)/100) * parseFloat(txt_CDisPer.value)))
                          txtRate.value = parseFloat(salerate);
                          txtAmount.value=parseFloat(salerate) * parseFloat(txtQty.value);                          
                          txtAmount.value = custRound(txtAmount.value,RatePrecision);
                        }
                        }
                        else
                        {
                        txtQty.disabled=false;
                        }

                        if (cmbAgainst.value == "1")
                        {
                            hidConsolidateItem.value = stritems[12];
                            txt_Consolidate.value = stritems[12];
                            
                        }
                        else
                        {
                            hidConsolidateItem.value = stritems[13];
                            txt_Consolidate.value = stritems[13];
                            
                        }

                        if (txt_Consolidate.value == "1")
                        {
                            txt_ConsolidateButton.value = "Yes"
                        }
                        else {
                            txt_ConsolidateButton.value = "No"
                        }

                        if (cmbAgainst.value == "1") {
                            txt_Taxid.value = stritems[13];
                            txt_AmountVat.value = stritems[14];
                        }
                        else
                        {
                            txt_Taxid.value = stritems[14];
                            txt_AmountVat.value = stritems[15];
                        }

                        fnTruncateDecimal(txtRate);
                        fnreplacezero(txtRate);
                    }
                ctrlColor();
            }
            
            
            function ctrlColor()
            {
                fnGetGridElements();
                var rateover = document.getElementById(pageCtrlBaseStr+"hidreateoverride"); 
                if(txt_CR.value=="1")
                {
                    txt_FixedRate.className=CustomerRateCtrl;
                }
                if(txt_CR.value=="2" )
                {
                    txt_FixedRate.className=ItemRateCtrl;
                }
                if(txt_CR.value=="4")
                {
                txt_FixedRate.className=ChangedRateCtrl;
                }
                if(txt_CR.value=="3")
                {
                txt_FixedRate.className=WithOutItemRateCtrl;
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
                        if (gv_ID.rows[i].cells[20].innerText == "1")
                            gv_ID.rows[i].cells[10].className=CustomerRate;

                        if (gv_ID.rows[i].cells[20].innerText == "2")
                            gv_ID.rows[i].cells[10].className=ItemRate;

                        if (gv_ID.rows[i].cells[20].innerText == "3")
                            gv_ID.rows[i].cells[10].className=WithOutItemRate;

                        if (gv_ID.rows[i].cells[20].innerText == "4")
                            gv_ID.rows[i].cells[10].className=ChangedRate ;
                    }
                    ctrlColor();
                    txt_FixedRate.style.cssClass="grid_color";
                }
            }
            //function fnclearCtrl()
            //{
            //    fnGetGridElements();
            //    txtPartnumber.value="";
            //    txtPartnumberID.value="";
            //    txt_Item.value="";
            //    txt_ItemID.value="";
            //    txtItemId.value="0";
            //    txt_FixedRate.value="";
            //    txtRate.value="";
            //    txtQty.value="";
            //    txtuom.value="";
            //    txtuomid.value="0";
            //    txtAmount.value="";
            //    txtUOMScale.value="0";
            //    txt_CR.value="0";
            //    txt_Description.value="";
//}

            function fnclearCtrl(flag) {
                
                fnGetGridElements();
                if (flag==1)
                { 
                    txtQuotationNo.value = "";
                    txtQuotationID.value = "0";
                    txt_ID.value = "0";
                }
                   
                    txtPartnumber.value = "";
                    txtPartnumberID.value = "";
                    txtItemCode.value = "";
                    txtItemCodeID.value = "";
                    txt_Item_DetailId_Id.value = "";
                    txt_Item.value = "";
                    txt_ItemID.value = "0";
                    txtItemId.value = "0";
                    txt_Description.value = "";
                    txt_FixedRate.value = "";
                    txt_IDisPer.value = "";
                    txt_CDisPer.value = "";
                    txtRate.value = "";
                    txtQty.value = "";
                    txtuom.value = "";
                    txtuomid.value = "0";
                    txtAmount.value = "";
                    txtUOMScale.value = "0";
                    txt_CR.value = "0";
                    btnConsolidate.disabled = false;
                
            }

            function fnvalidatepartnumber(selIndex)
            {
                var strerrmsg="";
                fnElements();
                fnGetGridElements();
                
                if(trimAll(txt_Date.value)=="")
                    strerrmsg+="Date \n"; 
                    
                if(trimAll(txt_CustomerID.value)=="") 
                    strerrmsg+="Customer Name\n";
                
                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    txtPartnumber.value="";
                    txt_Customer.value="";
                    document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
                    return false;
                }
                else
      {    
      if (selIndex==1)
      {
//        txt_Param=document.getElementById(Gridctrlstr+"txt_PartNumber_webfnparam");
//        txt_Customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
//        txt_Param.value="," + txt_Customerid.value +","+ hid_id.value +",'"+txt_Date.value+"'";
        return true;
        }
                
                        if (selIndex==2)
        {
       
                                    
     var strerrmsg = "";
     
      if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
      {
        strerrmsg+="Customer\n";       
      }
      
      if (cmbAgainst.value==2){
      if(document.getElementById(Gridctrlstr+"DDL_NO_id").value == "")
        {
            strerrmsg+="No\n";  
        }
      }
      
       if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        
        if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
        {
        document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
        }
        else
        {
        
        if(document.getElementById(Gridctrlstr+"DDL_NO_id").value == "")
        {
            document.getElementById(Gridctrlstr+"DDL_NO_txtsearch").focus();
        }
        }
        return false;
    }
    else
    {       
//    if (cmbAgainst.value==1){
//        txt_Param=document.getElementById(Gridctrlstr+"txt_Item_webfnparam");
//        txt_Customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
//        txtQNO=document.getElementById(Gridctrlstr+"DDL_NO_txtsearch")
//        txt_Param.value=",'" + txtQNO.value +"',"+ txt_Customerid.value +","+ hid_so.value + "," +cmbAgainst.value;
//        }
//        else
//        {
        txt_Param = document.getElementById(Gridctrlstr + "txt_Item_webfnparam");
        txt_Param.value = ",'" + txt_ID.value + "','" + hid_so.value + "'," +cmbAgainst.value;
//        }
        return true;
   
    }
        
       
//            txt_Param=document.getElementById(Gridctrlstr+"txt_Item_webfnparam");
//        txt_Customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
//        txt_Param.value="," + txt_Customerid.value +","+ hid_id.value +",'"+txt_Date.value+"'";
       
        }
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
    if (flagIndex == 0) {
         strParam =fnconcat("itemCode" , OleDbTypeVarChar  ,hidOLDPartNumber.value,1);
         strParam +=fnconcat("CurDate" , OleDbTypeDBDate  ,txt_Date.value,1);
         strParam += fnconcat("CustomerID", OleDbTypeInteger, txt_CustomerID.value, 1);
         fnCallWS("SalesOrderService", strParam, "GetItemData", fndirectresult)
    }
    else if (flagIndex == 1) {
        txtPartnumberID.value = hidNewItemID.value;
        txtPartnumber.value = hidNewPartNumber.value;
        fnCallWS("SearchList", hidNewItemID.value, "fnGetPartno", fndirectresultNew)
//        strParam =fnconcat("itemCode" , OleDbTypeVarChar  ,hidNewPartNumber.value,1);
//        strParam +=fnconcat("CurDate" , OleDbTypeDBDate  ,txt_Date.value,1);
//        strParam +=fnconcat("CustomerID" , OleDbTypeInteger  ,txt_CustomerID.value,1);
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


function validateProformaNo() {
    
    fnGetGridElements();
    fnElements();
    var strerrmsg = "";
    if (trimAll(txt_CustomerID.value) == "")
        strerrmsg = "Customer Name\n";

    if (strerrmsg != "") {
        alert("Select \n" + strerrmsg);
        txt_Customer.value = "";
        document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_txtsearch").focus();
        return false;
    }
    else {
        txt_Param = document.getElementById(Gridctrlstr + "DDL_NO_webfnparam");
        txt_Param.value = ",'" + txt_Date.value + "','" + txt_CustomerID.value + "','" + hid_so.value + "'";
        return true;
    }
}

function validateProformaItem() {
    fnGetGridElements();
    var strerrmsg = "";
    if (txtQuotationID.value == "") {
        strerrmsg = "No\n";
    }
    if (strerrmsg != "") {
        alert("Select \n" + strerrmsg);
        return false;
    }
    else {
        txt_Param = document.getElementById(Gridctrlstr + "DDL_PartNumber_webfnparam");
        txt_Param.value = ",'" + txt_ID.value + "','" + hid_so.value + "'";
        return true;
    }
}

function fnItemconsPopup()
{
    

    var strerrmsg = "";

    fnGetGridElements();
    fnElements();
    fnPGetGridElements();

    if (cmbAgainst.value == "1") {
        if (trimAll(txtPartnumberID.value) == "")
            strerrmsg += "Part Number\n";
    }
    else {
        if (trimAll(txtQuotationID.value) == "")
            strerrmsg += "No\n";
        if (trimAll(txtItemCodeID.value) == "")
            strerrmsg += "Part Number\n";
    }

    if (txt_Consolidate.value == "1")
    {
        
    }
    else
    {
        if (cmbAgainst.value == "1") {
            if (trimAll(txtPartnumberID.value) != "")
                strerrmsg += "This is not a consolidate item\n";
        }
        else
        {
            if ((trimAll(txtQuotationID.value) != "") || (trimAll(txtItemCodeID.value) != ""))
                strerrmsg += "This is not a consolidate item\n";
        }
    }
    

    if (strerrmsg != "")
    {
        alert("Enter Valid Data for.\n" + strerrmsg);
        return false;
    } 
    else
    {

        document.getElementById(pageCtrlBaseStr + "GRD_Conspop").style.display = "none";
        if (txt_SODetailId.value == "")
            txt_SODetailId.value = "0"

        if (txt_Item_DetailId_Id.value == "")
            txt_Item_DetailId_Id.value = "0"

        hidVoucherID.value = hid_so.value;
        hidVoucherDetailID.value = txt_SODetailId.value;
        hidQuotationID.value = txt_ID.value;
        hidQuotationDetailID.value = txt_Item_DetailId_Id.value;
        hidItemDetailID.value = txt_ItemID.value;
        
        pnlConsolidateItems.style.display = "table-cell";
        $(".fullscreenfadeConsItem").fadeTo(200, 1);
        postBackHiddenField(ctrlBasestrP + "hidConsolidatePostBack");
        //fnlock();
        //window.open("../General/GN_ConsolidateItemPopup.aspx?VoucherID=" + hid_so.value + "&VoucherDetailID=" + txt_SODetailId.value + "&QuotationID=" + txt_ID.value + "&QuotationDetailID=" + txt_Item_DetailId_Id.value + "&ItemDetailID=" + txt_ItemID.value);
        return true;
    }
    
}

//function fnlock() {
//    
//    var frmElements = document.aspnetForm.elements;
//    for (i = 0; i < frmElements.length; i++) {
//        var element = frmElements[i];
//       if(element.id == "input#IdeatecTransaction_ContentPlaceHolder1_btnClose1")
//        element.disabled = true;
//    }
//}
