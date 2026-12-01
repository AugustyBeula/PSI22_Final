// JScript File
 
  var masterctrl="IdeatecTransaction";
  var contentholder = "ContentPlaceHolder1";

  //var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  //var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  //var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
//var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";

//<<<------------------FOR TAB WORK @ VIGNESH--------------
  var ctrlstr = masterctrl + "_" + contentholder + "_" + "Tabs_Panel1" + "_" + "THIRDLEVEL" + "_" + "SECONDLEVEL" + "_";
  var ctrlBasestr = masterctrl + "_" + contentholder + "_";
  var ctrlSecondstr = masterctrl + "_" + contentholder + "_" + "Tabs_Panel1" + "_" + "THIRDLEVEL" + "_";
  var Gridctrlstr = masterctrl + "_" + contentholder + "_" + "Tabs_Panel1" + "_" + "THIRDLEVEL" + "_" + "SECONDLEVEL_" + "GV_IdeaGrid_ctl01_";
//------------------FOR TAB WORK @ VIGNESH-------------->>>

 
  var txtPartnumber;
  var txtPartnumberID;
  //var txtItem;
  var txtItemId;
  var txtRate;
  var txtQty;
  var txtAmount;
  var txtuom;
  var txtuomid;
  var lblMsg;
  var txt_IDisPer;
  var txt_SaleRate;
  var txt_CDisPer;
  var hid_customerid;
  var txt_UOMScale;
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
    
    var txt_Item;
    var txt_ItemID;
    var txt_Description1;
    var txt_Description2;
    var txt_RowOrder;

    // -- New Part Number Related Ctrl -- //    
  
  
//  var changedrate = "usrchange_rate"
//  var customerrate = "customer_rate"
//  var defaultrate = "withoutbranch_rate"
//  var branchrate = "txtbox"  


  
 function fnGeneral()
 {
 
 }
 
 function fnOpenPopUp()
     {
            
            
                txt_Date=document.getElementById(pageCtrlBaseStr+"txtDate");
                hidcustomerid=document.getElementById(pageCtrlBaseStr+"hidcustomerid");
                if(trimAll(hidcustomerid.value)=="")
                {
                 alert("Enter Customer Name");
                 return false;
                }
                 if(trimAll(txt_Date.value)=="")
                {
                    alert("Enter Valid Quotation Date");
                    return false;
                }
                 window.open("../Search/GN_QuotationItemSearchVer1.aspx?DtNm=SessQT&DetailFieldNm=QDetailId&chkRQ=1&ModIndex=1&customerid=" + hidcustomerid.value + "&Dt="+txt_Date.value);
            
     }   
     



 
     
     
 function fnGetGridElements()
         {
     
                    txtPartnumber=document.getElementById(Gridctrlstr+"txt_PartNumber_txtsearch");
                    txtPartnumberID=document.getElementById(Gridctrlstr+"txt_PartNumber_id");
                    txt_Item=document.getElementById(Gridctrlstr+"txt_Item_txtsearch");
                    txt_ItemID=document.getElementById(Gridctrlstr+"txt_Item_id");
                    //txtItem=document.getElementById(Gridctrlstr+"txt_Item");
                    txtItemId = document.getElementById(Gridctrlstr + "txt_Itemid");
                    txtRate=document.getElementById(Gridctrlstr+"txt_Rate");
                    txtQty=document.getElementById(Gridctrlstr+"txt_Qty");
                    txtuom=document.getElementById(Gridctrlstr+"txt_uom");
                    txtuomid=document.getElementById(Gridctrlstr+"txt_uomid");
                    txtAmount=document.getElementById(Gridctrlstr+"txt_Amount");
                    txt_IDisPer=document.getElementById(Gridctrlstr+"txt_IDisPer");
                    txt_SaleRate=document.getElementById(Gridctrlstr+"txt_SaleRate");
                    txt_CDisPer=document.getElementById(Gridctrlstr+"txt_CDisPer");
                    txt_UOMScale=document.getElementById(Gridctrlstr+"txt_UOMScale");
                    txt_CR=document.getElementById(Gridctrlstr+"txt_CR");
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
                    txt_Description1=document.getElementById(Gridctrlstr+"txt_Description1");
                    txt_Description2=document.getElementById(Gridctrlstr+"txt_Description2");
                    txt_ColumnSort=document.getElementById(Gridctrlstr+"txt_ColumnSort");
                    txt_AmountVat=document.getElementById(Gridctrlstr+"txt_AmountVat");
                    txt_Taxid = document.getElementById(Gridctrlstr + "txt_Taxid");
                    txt_RowOrder = document.getElementById(Gridctrlstr + "txt_RowOrder");
                    // -- New Part Number Related Ctrl -- //  
          }
          
           
          
         function fnGridValidate()
            {
                     
                     var strerrmsg="";
                     fnGetGridElements();                     
                     fnGridBtnCtrl(false, ctrlstr);
                    var hidqtyoverride=document.getElementById(pageCtrlBaseStr+"hidqtyoverride");
                                    
                     if(trimAll(txtPartnumberID.value)=="") 
                        strerrmsg+="Part Number\n";
                        
                     if(trimAll(txt_ItemID.value)=="") 
                        strerrmsg+="Item\n";
                        
                        var tc=txt_Description2.value.length;
                        if(tc>1500)
                       strerrmsg+="Item Describtion2 length with in 1500 Characters\n"; 
                        
                     if(trimAll(txtRate.value)=="" || parseFloat(txtRate.value)==0) 
                        strerrmsg+="Rate should be greater than zero\n";
                        
                     if(trimAll(txtQty.value)=="" || parseFloat(txtQty.value)==0) 
                        strerrmsg+="Qty should be greater than zero\n";
                        
                     if(parseFloat(txt_IDisPer.value)>0 && parseFloat(txt_CDisPer.value)>0) 
                       strerrmsg+="Give any one Discount \n";
                       
                     if(parseFloat(txt_IDisPer.value)>0)           
                     {
                        txt_IDisPer.value=custRound(txt_IDisPer.value,RatePrecision); 
                        if(fn2Decimal_2(trimAll(txt_IDisPer.value))==false)
                            strerrmsg+="Item Discount Should be 99.99\n";
                     }
                     
                     if(parseFloat(txt_CDisPer.value)>0)           
                     {
                        txt_CDisPer.value=custRound(txt_CDisPer.value,RatePrecision); 
                        if(fn2Decimal_2(trimAll(txt_CDisPer.value))==false)
                            strerrmsg+="Customer Discount Should be 99.99\n";
                     }
                     
                     if(trimAll(txtAmount.value)=="") 
                       strerrmsg+="Amount\n";
                    
                     if (trimAll(txt_RowOrder.value) == "")
                         strerrmsg += "Row Order \n";

                     if (trimAll(txt_RowOrder.value) > 999)
                         strerrmsg += "Row Order should be less than or equal to 999\n";
                   
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            fnGridBtnCtrl(true, ctrlstr);
                            return false;
                        }
                     else
                    {
                        fnTruncateDecimal(txtAmount);
                        fnTruncateDecimal(txtRate);
                        fnTruncateDecimal(txt_SaleRate);
                        fnTruncateDecimal(txt_IDisPer);
                        fnTruncateDecimal(txt_CDisPer);
                        fnTruncateDecimal(txtQty);
                        return true;
                    }
                        
                        
            }
        
        
//            function fnChange()
//            {
//                var strerrmsg="";
//                fnGetGridElements();

//                var txtUOMScale = document.getElementById(Gridctrlstr+"txt_UOMScale");

//                if(trimAll(txtRate.value)=="") 
//                    txtRate.value="0.00"

//                if(fnIsValidNumber(txtRate.value)==false)
//                {
//                    txtRate.value="";
//                    txt_SaleRate.value="";
//                    txtAmount.value="";
//                    return false;
//                }

//                if(fnIsValidNumber(txt_IDisPer.value)==false || fnIsValidNumber(txt_CDisPer.value)==false)
//                {
//                    txt_CDisPer.value="";
//                    txt_IDisPer.value="";
//                    txt_SaleRate.value=txtRate.value;
//                    txtAmount.value="";
//                    return false;
//                }
//                if(fnIsValidNumber(txtQty.value)==false)
//                {
//                    txtQty.value="";
//                    txtAmount.value="";
//                    return false;
//                }   
//                if(trimAll(txtQty.value)=="") 
//                    txtQty.value="0.00"                        

//                if(trimAll(txt_IDisPer.value)=="") 
//                    txt_IDisPer.value="0.00"

//                if(trimAll(txt_SaleRate.value)=="") 
//                    txt_SaleRate.value="0.00"

//                if(trimAll(txt_CDisPer.value)=="") 
//                    txt_CDisPer.value="0.00"

//                if(parseFloat(txtQty.value)!=0)
//                    txtQty.value=custRound(txtQty.value,txtUOMScale.value);

//                var salerate =(parseFloat(txtRate.value) - ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value)))
//                salerate=(salerate - (salerate/100 * parseFloat(txt_CDisPer.value)))              
//                txtAmount.value =   parseFloat(salerate) * parseFloat(txtQty.value)         
//                txt_SaleRate.value = salerate;

//                fnreplacezero(txtAmount);
//                fnreplacezero(txtRate);
//                fnreplacezero(txt_SaleRate);
//                fnreplacezero(txt_IDisPer);
//                fnreplacezero(txt_CDisPer);
//                fnreplacezero(txtQty);       

//                if(strerrmsg!="")
//                {
//                    alert("Enter Valid Data for.\n" +strerrmsg);
//                    return false;
//                }
//                else
//                    return true;
//            }
            function fnChangeRate()
            {
                var strerrmsg="";
                fnGetGridElements();
                
                
               
                var txtUOMScale = document.getElementById(Gridctrlstr+"txt_UOMScale");

                if(trimAll(txtRate.value)=="") 
                    txtRate.value="0.00"

                if(fnIsValidNumber(txtRate.value)==false)
                {
                    txtRate.value="";
                    txt_SaleRate.value="";
                    txtAmount.value="";
                    return false;
                }

                if(fnIsValidNumber(txt_IDisPer.value)==false || fnIsValidNumber(txt_CDisPer.value)==false)
                {
                    txt_CDisPer.value="";
                    txt_IDisPer.value="";
                    txt_SaleRate.value=txtRate.value;
                    txtAmount.value="";
                    return false;
                }
                if(fnIsValidNumber(txtQty.value)==false)
                {
                    txtQty.value="";
                    txtAmount.value="";
                    return false;
                }   
                if(trimAll(txtQty.value)=="") 
                    txtQty.value="0.00"                        

                if(trimAll(txt_IDisPer.value)=="") 
                    txt_IDisPer.value="0.00"

                if(trimAll(txt_SaleRate.value)=="") 
                    txt_SaleRate.value="0.00"

                if(trimAll(txt_CDisPer.value)=="") 
                    txt_CDisPer.value="0.00"

                if(parseFloat(txtQty.value)!=0)
                    txtQty.value=custRound(txtQty.value,txtUOMScale.value);

                var salerate =(parseFloat(txtRate.value) - ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value)))
                salerate=(salerate - (salerate/100 * parseFloat(txt_CDisPer.value)))              
                txtAmount.value =   parseFloat(salerate) * parseFloat(txtQty.value)         
                txt_SaleRate.value = salerate;

                fnreplacezero(txtAmount);
                fnreplacezero(txtRate);
                fnreplacezero(txt_SaleRate);
                fnreplacezero(txt_IDisPer);
                fnreplacezero(txt_CDisPer);
                fnreplacezero(txtQty);       

                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
                else
                    txtRate.className="usrchange_ratectrl";
                    txtRate.disabled=false;
                    txt_CR.value=4;
                    ctrlColor();
                    return true;
            }
   
   function fnChangeSaleRate()
   {
        fnGetGridElements();
        txtRate.value = parseFloat(txt_SaleRate.value) + ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value));
        txtRate.value=custRound(txtRate.value,2)
        fnChange();
   }
   
        
    
                 function fnSelectItem(selIndex)
                   {
                     
                    fnElements();
                    fnGetGridElements();
                    hid_customerid = document.getElementById(pageCtrlBaseStr + "hidcustomerid");
                    if(trimAll(hid_customerid.value)=="")
                       {  
                            alert("Enter Customer Name");
                            return false;
                        }
                     // -- New Part Number Related Ctrl -- //   
                if(selIndex==1)
                {              
                var Itemcode = new Array();
                var strtxt=txtPartnumber.value;
                Itemcode = strtxt.split(",");
                if (Itemcode.length > 1) {
                txtPartnumber.value = Itemcode[0];
                if (Itemcode[2] == txtPartnumberID.value) {
                    var strParam = "";
                    strParam = fnconcat("itemcode", OleDbTypeVarChar, Itemcode[0], 1);
                    strParam += fnconcat("CustomerID", OleDbTypeInteger, hid_customerid.value, 1);
                    strParam += fnconcat("BranchID", OleDbTypeInteger, "BranchID", 1);
                    strParam += fnconcat("CurrentDate", OleDbTypeDBDate, txt_Date.value, 0);
                    fnCallWS("QuotationService", strParam, "fn_GetItemData", "fn_RetItemDet")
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
                }
                
                if (selIndex == 2) {
                    var Itemcode = new Array();
                    var strtxt = txt_Item.value;
                    Itemcode = strtxt.split(",");
                    if (Itemcode.length > 1) {
                        txt_Item.value = Itemcode[0];
                        txtPartnumber.value = Itemcode[1];
                        txtPartnumberID.value = document.getElementById(Gridctrlstr + "txt_Item_id").value;
                        var strParam = "";
                        strParam = fnconcat("itemcode", OleDbTypeVarChar, Itemcode[1], 1);
                        strParam += fnconcat("CustomerID", OleDbTypeInteger, hid_customerid.value, 1);
                        strParam += fnconcat("BranchID", OleDbTypeInteger, "BranchID", 1);
                        strParam += fnconcat("CurrentDate", OleDbTypeDBDate, txt_Date.value, 0);
                        fnCallWS("QuotationService", strParam, "fn_GetItemData", "fn_RetItemDet")
                    }
                }
                // -- New Part Number Related Ctrl -- //      
                                             
                     //   QuotationService.fn_GetItemData(Itemcode[0],hid_customerid.value,txt_Date.value,fn_RetItemDet)
                    //postBackHiddenField(ctrlSecondstr+'HiddenSecondLevel');
                        
                  }
                  
                  function fnvalidatepartnumber()
                  {
                var strerrmsg="";
                fnElements();
                fnGetGridElements();
                
                if(trimAll(txt_Date.value)=="")
                    strerrmsg+="Date \n"; 
                    
                if(trimAll(usrctrlCustomerID.value)=="") 
                    strerrmsg+="Customer Name\n";
                
                if (cboType.value == "-1") {
                    strerrmsg += "Type\n";
                }

                if (cboType.value == "2")
                    if (cboPrevQuotationNo.value == "-1")
                        strerrmsg += "Prev Q.No\n";

                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    txtPartnumber.value="";
                    document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
                    return false;
                }
                else
                {
                    txt_Param = document.getElementById(Gridctrlstr + "txt_Item_webfnparam")

                    var PrevQID = "";
                    if (cboPrevQuotationNo.value == "")
                        PrevQID = "0";
                    else
                        PrevQID = cboPrevQuotationNo.value;

                    txt_Param.value = " ," + cboType.value + "," + PrevQID;
                    return true;
                }
               } 
                  
 
                    
    function fn_RetItemDet(result)
            {
        
                fnGetGridElements();
                fnElements();
                var stritemdet = result;
                var stritems = stritemdet.split("^");
                var rateover = document.getElementById(pageCtrlBaseStr+"hidreateoverride"); 
                 if (stritems.length !=0)
                    {
                    
                    
//                     if(rateover.value=="0")
//                        {       
//                            txtRate.disabled=true;
//                            //   txt_SaleRate.disabled=true;
//                            txt_IDisPer.disabled=true;
//                            txt_CDisPer.disabled=true;



//                            txtRate.className="txtbox_bold";
//                            //txt_SaleRate.className="txtbox_bold";
//                            txt_IDisPer.className="txtbox_bold";
//                            txt_CDisPer.className="txtbox_bold";

//                        } else
//                        {       
//                            txtRate.disabled=false;
//                            //  txt_SaleRate.disabled=false;
//                            txt_IDisPer.disabled=false;
//                            txt_CDisPer.disabled=false;



//                            txtRate.className="txtbox";
//                           // txt_SaleRate.className="txtbox";
//                            txt_IDisPer.className="txtbox";
//                            txt_CDisPer.className="txtbox";   
//                        }
                        
                            txtRate.value=custRound(txtRate.value,RatePrecision);
                            txt_Item.value= stritems[0];
                            txt_ItemID.value = stritems[1];
                            //txtItem.value = stritems[0];
                            txtItemId.value = stritems[1];
                            txtRate.value = custRound(stritems[2],RatePrecision);
                            txt_SaleRate.value = custRound(stritems[3],RatePrecision);
                            txt_IDisPer.value = custRound(stritems[4],RatePrecision);
                            txt_CDisPer.value = custRound(stritems[5],RatePrecision);
                            txtuom.value = stritems[6];
                            txtuomid.value = stritems[7];
                            txt_UOMScale.value = stritems[8];
                            txtQty.value = custRound(stritems[9],stritems[8]);
                            txt_CR.value =stritems[10];
                            txt_Description1.value=stritems[11];
                            txt_Description2.value=stritems[12];
                            txt_Taxid.value = stritems[13];
                            txt_AmountVat.value = stritems[14];
                            txt_RowOrder.value = parseInt(parseInt(hidRowOrder.value) + 10);
                            
                            fnreplacezero(txt_SaleRate);
                            fnreplacezero(txt_Date);
                            fnreplacezero(txt_IDisPer);
                            fnreplacezero(txt_CDisPer);
                            fnreplacezero(txtQty);
                            fnreplacezero(txtAmount);
                            fnreplacezero(txtRate);
                            ctrlColor();
                    }
                    
            }


            function ctrlColor()
            {
                fnGetGridElements();
                var rateover = document.getElementById(pageCtrlBaseStr+"hidreateoverride"); 
                if(txt_CR.value=="1")
                {
                    txtRate.className=CustomerRateCtrl;
                    if(rateover.value=="1")
                    {
                    txt_IDisPer.disabled=true;
                    txt_CDisPer.disabled=true;
                    txt_IDisPer.className="txtbox_bold";
                    txt_CDisPer.className="txtbox_bold";
                    txt_IDisPer.value="";
                    txt_CDisPer.value="";
                    }
                    else
                    {
                    txtRate.disabled=true;
                    txt_IDisPer.disabled=true;
                    txt_CDisPer.disabled=true;
                    txt_IDisPer.className="txtbox_bold";
                    txt_CDisPer.className="txtbox_bold";
                    txt_IDisPer.value="";
                    txt_CDisPer.value="";
                    }
                    
                }
                if(txt_CR.value=="2" )
                {
                    txtRate.className=ItemRateCtrl;
                    if(rateover.value=="1")
                    {
                        txt_IDisPer.disabled=false;
                        txt_CDisPer.disabled=false;
                        txt_IDisPer.className="txtbox";
                        txt_CDisPer.className="txtbox";
                    }
                    else
                    {
                        txtRate.disabled=true;
                        txt_IDisPer.disabled=true;
                        txt_CDisPer.disabled=true;
                        txtRate.className=ItemRateCtrl_Bold;
                        txt_IDisPer.className="txtbox_bold";
                        txt_CDisPer.className="txtbox_bold";
                    }
                }
                if(txt_CR.value=="4")
                {
                    txtRate.className=ChangedRateCtrl;
                    if(rateover.value=="1")
                    {
                        txt_IDisPer.disabled=false;
                        txt_CDisPer.disabled=false;
                        txt_IDisPer.className="txtbox";
                        txt_CDisPer.className="txtbox";
                    }
                                        else
                    {
                        txtRate.disabled=true;
                        txt_IDisPer.disabled=true;
                        txt_CDisPer.disabled=true;
                        txtRate.className=ChangedRateCtrl_Bold
                        txt_IDisPer.className="txtbox_bold";
                        txt_CDisPer.className="txtbox_bold";
                    }
                }
                if(txt_CR.value=="3")
                {
                    txtRate.className=WithOutItemRateCtrl;
                    if(rateover.value=="1")
                    {
                        txt_IDisPer.disabled=false;
                        txt_CDisPer.disabled=false;
                        txt_IDisPer.className="txtbox";
                        txt_CDisPer.className="txtbox";
                    }
                    else
                    {
                        txtRate.disabled=true;
                        txt_IDisPer.disabled=true;
                        txt_CDisPer.disabled=true;
                        txtRate.className=WithOutItemRateCtrl_Bold
                        txt_IDisPer.className="txtbox_bold";
                        txt_CDisPer.className="txtbox_bold";
                    }
                }
            }

                
 
        
            function fncolorgrid()
            {

                gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                if (gv_ID!= null)
                {
                    for(i=0;i<gv_ID.rows.length;i++)
                    {            
                        if (gv_ID.rows[i].cells[15].innerText == "1")
                        gv_ID.rows[i].cells[4].className=CustomerRate;

                        if (gv_ID.rows[i].cells[15].innerText == "2")
                        gv_ID.rows[i].cells[4].className=ItemRate;

                        if (gv_ID.rows[i].cells[15].innerText == "3")
                        gv_ID.rows[i].cells[4].className=WithOutItemRate;

                        if (gv_ID.rows[i].cells[15].innerText == "4")
                        gv_ID.rows[i].cells[4].className=ChangedRate ;
                    }
                    fnGetGridElements();
                    ctrlColor();
                    txtRate.style.cssClass="grid_color";
                }
            }


function fnFormatGrid()
        {
        
    var hid_MaxUomScale = document.getElementById(masterctrl + "_" + contentholder + "_" + "Tabs_Panel1" + "_" + "THIRDLEVEL_hidMaxUomScale");
    var hid_GridFormat = document.getElementById(masterctrl + "_" + contentholder + "_" + "Tabs_Panel1" + "_" + "hidGridFormat");
    //var hidGridFormatLabour=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormatLabour");
    var hidGridFormatOC = document.getElementById(masterctrl + "_" + contentholder + "_" + "Tabs_Panel1" + "_" + "hidGridFormatOC");
              if(trimAll(hid_GridFormat.value)!="")
              {
                var strData =hid_GridFormat.value; 
                fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
              }
               
              if(trimAll(hidGridFormatOC.value)!="")
              {
                var strData =hidGridFormatOC.value; 
                fnFormatIdeaGrid(pageCtrlStroc+"GV_IdeaGrid",strData,2);
              }
              
                    fnGetGridElements();
                        fnreplacezero(txt_SaleRate);
                        fnreplacezero(txt_Date);
                        fnreplacezero(txt_IDisPer);
                        fnreplacezero(txt_CDisPer);
             
                        fnreplacezero(txtQty);
                        fnreplacezero(txtAmount);
                        
             //   fn_SetCtrlColors();
           
             fncolorgrid();
             fndisplaytaxsum(); 
             ctrlColor();
             fnload(1);
              }
              
 
 function fndisplaytaxsum()
        {
            var gvtax=document.getElementById(pageCtrlBaseStr+"gvtax")
            
            if(gvtax!=null)
            {
                document.getElementById(pageCtrlBaseStr + "pnltaxsum").style.display = "table-cell"
            } 
            else
            {
                document.getElementById(pageCtrlBaseStr+"pnltaxsum").style.display="none"
            }
        }
 
 
      
       function fn_ValidatePartno()
 {
           
       fnElements();
       fnGetGridElements();        
         
                                 
     var strerrmsg = "";
     
      if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
      {
        strerrmsg+="Customer\n";       
      }

      if (cboType.value == "-1") {
          strerrmsg += "Type\n";
      }

      if (cboType.value == "2")
          if (cboPrevQuotationNo.value == "-1")
              strerrmsg += "Prev Q.No\n";

       if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
        {
            document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
        }
        return false;
    }
    else
       {
           txt_Param = document.getElementById(Gridctrlstr + "txt_PartNumber_webfnparam")

           var PrevQID = "";
           if (cboPrevQuotationNo.value == "")
               PrevQID = "0";
           else
               PrevQID = cboPrevQuotationNo.value;

           txt_Param.value = " ," + cboType.value + "," + PrevQID;
        return true;
    }
      
      }
 
 
//    function fnChange(flage)
//    {
//        var strerrmsg="";
//        fnGetGridElements();
//        var txtUOMScale = document.getElementById(Gridctrlstr+"txt_UOMScale");

//        if(flage=="1")
//        {
//            if(fnIsValidNumber(txtRate.value)==false)
//                txtRate.value="";
//                
//            if(trimAll(txtRate.value)=="") 
//                strerrmsg +="Rate \n";
//            
//            if(fnIsValidNumber(txtRate.value)==false)
//            {
//                txtRate.value="";
//                txt_SaleRate.value="";
//                txtAmount.value="";
//            }
//            if(strerrmsg=="")
//                txt_CR.value="4";
//        }
//        if(flage=="2")
//        {
//            if(fnIsValidNumber(txtQty.value)==false)
//                txtQty.value="";
//                
//            if(trimAll(txtQty.value)=="") 
//                strerrmsg +="Qty \n";
//        }
//        if(strerrmsg!="")
//            {
//                alert("Enter Valid Data for.\n" +strerrmsg);
//                return false;
//            }
//        if(strerrmsg=="")
//        {
//            txtRate.value=custRound(txtRate.value,RatePrecision);
//            txtQty.value=custRound(txtQty.value,txtUOMScale.value);
//            
//            if(trimAll(txtRate.value)=="") 
//                txtRate.value="0.00"
//            
//            if(trimAll(txt_IDisPer.value)=="") 
//                txt_IDisPer.value="0.00"

//            if(trimAll(txt_CDisPer.value)=="") 
//                txt_CDisPer.value="0.00"

//            var salerate =(parseFloat(txtRate.value) - ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value)))
//            salerate=(salerate - (salerate/100 * parseFloat(txt_CDisPer.value)))              
//            txtAmount.value =   parseFloat(salerate) * parseFloat(txtQty.value)         
//            txt_SaleRate.value = salerate;

//            txtAmount.value =parseFloat(txt_SaleRate.value) * parseFloat(txtQty.value);
//            txtAmount.value=custRound(txtAmount.value,RatePrecision);
//          
//            fnreplacezero(txtAmount);
//            fnreplacezero(txtRate);
//            fnreplacezero(txt_SaleRate);
//            fnreplacezero(txt_IDisPer);
//            fnreplacezero(txt_CDisPer);
//            fnreplacezero(txtQty);       
//            ctrlColor();
//            if(fnIsValidNumber(txtAmount.value)==false)
//            txtAmount.value="";
//            return true;
//        }
//    }

function fnChange(flage)
        {
            var strerrmsg="";
            fnGetGridElements();
            var txtUOMScale = document.getElementById(Gridctrlstr+"txt_UOMScale");
        
            if(flage=="1")
            {
                if(fnIsValidNumber(txtRate.value)==false)
                    txtRate.value="";
                    
                if(trimAll(txtRate.value)=="") 
                    strerrmsg +="Rate \n";
                
                if(fnIsValidNumber(txtRate.value)==false)
                {
                    txtRate.value="";
                    txt_SaleRate.value="";
                    txtAmount.value="";
                }
                if(strerrmsg=="")
                    txt_CR.value="4";
            }
            if(flage=="2")
            {
                if(fnIsValidNumber(txtQty.value)==false)
                    txtQty.value="";

                if(trimAll(txtQty.value)=="") 
                    strerrmsg +="Qty \n";
            }
            if (flage == "3")
            {
                txt_RowOrder.value = custRound(txt_RowOrder.value, 0);
            }
            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                return false;
            }
            if(strerrmsg=="")
            {
                txtRate.value=custRound(txtRate.value,RatePrecision);
                txtQty.value=custRound(txtQty.value,txtUOMScale.value);
                
                if(trimAll(txtRate.value)=="") 
                    txtRate.value="0.00"
                
                if(trimAll(txt_IDisPer.value)=="") 
                    txt_IDisPer.value="0.00"

                if(trimAll(txt_CDisPer.value)=="") 
                    txt_CDisPer.value="0.00"

                var salerate =(parseFloat(txtRate.value) - ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value)))
                salerate=(salerate - (salerate/100 * parseFloat(txt_CDisPer.value)))              
                txtAmount.value =   parseFloat(salerate) * parseFloat(txtQty.value)         
                txt_SaleRate.value = salerate;
                txt_SaleRate.value=custRound(txt_SaleRate.value,RatePrecision);
                
                txtAmount.value =parseFloat(txt_SaleRate.value) * parseFloat(txtQty.value);
                txtAmount.value=custRound(txtAmount.value,RatePrecision);
                txt_IDisPer.value=custRound(txt_IDisPer.value,RatePrecision);
                txt_CDisPer.value=custRound(txt_CDisPer.value,RatePrecision);
                fnreplacezero(txtAmount);
                fnreplacezero(txtRate);
                fnreplacezero(txt_SaleRate);
                fnreplacezero(txt_IDisPer);
                fnreplacezero(txt_CDisPer);
                fnreplacezero(txtQty);       
                ctrlColor();
                if(fnIsValidNumber(txtAmount.value)==false)
                txtAmount.value="";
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
         strParam =fnconcat("itemcode" , OleDbTypeVarChar  ,hidOLDPartNumber.value,1);
         strParam +=fnconcat("CustomerID" , OleDbTypeInteger ,hid_customerid.value,1);
         strParam +=fnconcat("BranchID" , OleDbTypeInteger, "BranchID",1);
         strParam += fnconcat("CurrentDate", OleDbTypeDBDate, txt_Date.value, 0);
         fnCallWS("QuotationService", strParam, "fn_GetItemData", "fn_RetItemDet")
         
    }
    else if (flagIndex == 1)
     {
        txtPartnumberID.value = hidNewItemID.value;
        txtPartnumber.value = hidNewPartNumber.value;
        fnCallWS("SearchList", hidNewItemID.value, "fnGetPartno", fndirectresultNew)
//        strParam =fnconcat("itemcode" , OleDbTypeVarChar  ,hidNewPartNumber.value,1);
//        strParam +=fnconcat("CustomerID" , OleDbTypeInteger ,hid_customerid.value,1);
//        strParam +=fnconcat("BranchID" , OleDbTypeInteger, "BranchID",1);
//        strParam +=fnconcat("CurrentDate" , OleDbTypeDBDate  ,txt_Date.value,0);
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
        fnSelectItem();
    }
}
