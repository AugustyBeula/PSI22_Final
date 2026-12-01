//// JScript File
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_" ;
  var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
  var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     
  
  var txt_PartNumber;
  var txtPartnumberID;
  var txt_Item;
  var txt_ItemID;
  var txt_ItemRate;
  var txt_LCustRate;
  var txt_Date;
  var txt_NCustRate;
  var txt_CustomerItemRateID;
  var txt_DelFlg;
  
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
            txt_PartNumber=document.getElementById(Gridctrlstr+"txt_PartNumber_txtsearch");
            txtPartnumberID=document.getElementById(Gridctrlstr+"txt_PartNumber_id");
            txt_Item=document.getElementById(Gridctrlstr+"txt_Item");
            txt_ItemID=document.getElementById(Gridctrlstr+"txt_ItemID");
            txt_ItemRate=document.getElementById(Gridctrlstr+"txt_ItemRate");
            txt_LCustRate=document.getElementById(Gridctrlstr+"txt_LCustRate");
            txt_Date=document.getElementById(Gridctrlstr+"txt_Date");
            txt_NCustRate=document.getElementById(Gridctrlstr+"txt_NCustRate");
            btn_item=document.getElementById(Gridctrlstr+"btn_Item");
            txt_CustomerItemRateID=document.getElementById(Gridctrlstr+"txt_CustomerItemRateID");
            txt_DelFlg=document.getElementById(Gridctrlstr+"txt_DelFlg");
            txt_ChangeIndex=document.getElementById(ctrlSecondstr+"txtChangeIndex");
            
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
                        
                    lblGridError.innerText="";
                        
                     if(trimAll(hid_CustomerID.value)=="")
                        hid_CustomerID.value="0";
                        
                     if(trimAll(hid_CustomerID.value)=="0")
                        strerrmsg+="Customer Name\n";
                    
                     if(trimAll(txt_PartNumber.value)=="")
                        strerrmsg+="PartNumber \n";
                     
                     if(trimAll(txt_NCustRate.value)=="")
                        txt_NCustRate.value="0";
                        
                     fnreplacezero(txt_NCustRate);   
                         
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            fnGridBtnCtrl(true, pageCtrlStr);
                            return false;
                        }
                    else
                       
                    //    fnTruncateDecimal(txt_NCustRate);
                    //    fnreplacezero(txt_NCustRate);
                        return true;
            }
        
        
    function fnChange(flag)
        {
            var strerrmsg="";
            fnGetGridElements();
           
           if(flag==1)
            {
               
                if(strerrmsg!="")
                    {
                        alert("Enter Valid Data for.\n" +strerrmsg);
                        return false;
                    }
                if(strerrmsg=="")
                    {
                        txt_NCustRate.value=custRound(txt_NCustRate.value,RatePrecision);
                        return true;
                    }
              }
        }
        
            
               
                 
            function fnSelectItem(selIndex)
                {
                   var strerrmsg="";
                   fnElements();
                   fnGetGridElements();
                    txt_ChangeIndex.value=selIndex;
                    
                     if(selIndex==1)
                        {
                         
                         if(trimAll(hid_CustomerID.value)=="")
                            hid_CustomerID.value="0";
                            
                         if(trimAll(hid_CustomerID.value)=="0")
                            strerrmsg +="Customer Name \n";
                               
                         if(trimAll(txt_PartNumber.value)=="")
                            strerrmsg += "Ledger Name \n";
                            
                        if(strerrmsg!="")
                            {
                                alert("Enter Valid Data for.\n" +strerrmsg);
                                txt_PartNumber.value="";
                                return false;
                            }
                             // -- New Part Number Related Ctrl -- // 
                                   
                            var Itemcode = new Array();
                            var strtxt=txt_PartNumber.value;
                            Itemcode = strtxt.split(",");
                            if (Itemcode.length > 1) {
                                txt_PartNumber.value = Itemcode[0];
                                if (Itemcode[2] == txtPartnumberID.value) {
                                    CustRateService.GetItemData(Itemcode[0], hid_CustomerID.value, txtDate.value, directresult)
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
                    //postBackHiddenField(ctrlSecondstr+'HiddenSecondLevel');
                    
                }
    
////     shan   function fnTruncateDecimal(textbox)
////            {

////            if (textbox.value!="")
////                {
////                    var fx = parseFloat(textbox.value)
////                    textbox.value= fx.toFixed(2);
////                }
////                else
////                {
////                    textbox.value="0.00"
////                }

////            }  

////        function fnreplacezero(textbox)   
////            {

////            if (parseFloat(textbox.value)==0)
////                textbox.value=""

////            }
////                    
        function directresult(result)
            {

                fnGetGridElements();
                var stritemdet = result;
                var stritems = stritemdet.split("^");

                if (stritems.length !=0)
                    {
                        fnTruncateDecimal(txt_ItemRate);
                        fnTruncateDecimal(txt_LCustRate);
                        fnTruncateDecimal(txt_NCustRate);
                        
                        txt_Item.value = stritems[0];
                        txt_ItemID.value = stritems[1];
                        txt_ItemRate.value = stritems[2];
                        txt_LCustRate.value = stritems[3];
                        txt_Date.value = stritems[4];
                        txt_CustomerItemRateID.value = stritems[5];
                        fnTruncateDecimal(txt_ItemRate);
                        fnTruncateDecimal(txt_LCustRate);
//                      fnTruncateDecimal(txt_NCustRate);
                        fnreplacezero(txt_Date);
                        fnreplacezero(txt_LCustRate);
                        fnreplacezero(txt_NCustRate);
                     if(parseFloat(txt_ItemRate.value)!=0)
                     txt_ItemRate.value=custRound(txt_ItemRate.value,RatePrecision);
                        
                    }
            }

 function clearboxes()
      {
        txt_Item.value ="";
        txt_ItemID.value ="0";
        txt_ItemRate.value ="0";
        txt_LCustRate.value ="0";
        txt_Date.value ="";
        txt_CustomerItemRateID.value ="0";
        txt_NCustRate.value="0";
        }
  
  function validatepartnumber()
      {
 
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
    function fnPartnoSelect(flagIndex) {
     
        fnGetGridElements();
        fnElements();
        if (flagIndex == 0) 
        {
            strParam = fnconcat("itemCode", OleDbTypeVarChar, hidOLDPartNumber.value, 1);
            strParam += fnconcat("CurDate", OleDbTypeDBDate, txt_Date.value, 1);
            CustRateService.GetItemData(hidOLDPartNumber.value,hid_CustomerID.value,txtDate.value,directresult)
        }
        else if (flagIndex == 1)
         {
            txtPartnumberID.value = hidNewItemID.value;
            txt_PartNumber.value = hidNewPartNumber.value;
            fnCallWS("SearchList", hidNewItemID.value, "fnGetPartno", fndirectresultNew)
//            CustRateService.GetItemData(hidNewPartNumber.value,hid_CustomerID.value,txtDate.value,directresult)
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
            txt_PartNumber.value = stritems[1];
            txtPartnumberID.value = stritems[0];
            fnSelectItem(1);
        }
    }
