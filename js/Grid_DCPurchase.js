// JScript File
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr2=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
  var ctrlBasestr2=masterctrl +"_" + contentholder+"_" ;
  var ctrlSecondstr2=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
  var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var txtPartnumber; 
  var txtPartnumberid;
  var txtPartnumberidno;
  var txtItem;
  var ddPOItem;
  var txtItemId;
  var txtRate;
  var txtQty;
  var txtuom;
  var txtuom_Id;
  var txtuomid;
  var txtAmount;
  var txtPOID;
  var lblMsg;
  var SelItem; 
  var txt_ChangeIndex;     
  var txt_EnterableQty;
  var hidqtyoverridable;
  var txt_PONO;
  var txtCurrentQty;
  var txt_BaseUomScale;
  var btn_PONO;
  var btn_PartNumber;
  var hidreateoverride
  var bolformreset=false;
  var txt_PONOID;
  var txt_CR;
  var txt_DelFlg;
  var txtPODate;
  
  var txt_UomScale;
  var txtBaseRate;
  var txtBaseQty;
  var txtBaseuom;
  var txtBaseuomid;
  
  var txt_Packing;
  var txt_SerialNoType;
  var txt_SerialNoName;
  var hid_RowEdit;
  var HidSerialType;
  var HidSerialFlag;     
  var HidPOQty;
  var HidPOPack;
  var HidPOScale;
  var pnlSerialNo;
  var grdSerialNo;  
  var HidAllowedPOQty;
  var HidPackCount;
  var HidItemID;
  var HidPODetailID;
  var txtPODetailId;
  var hid_RowStatus;
  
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

var HidPartNumber;
  
 function fnElements()
 {
            txt_PONO=document.getElementById(Gridctrlstr+"txt_PONO_txtsearch");
            txt_PONOID=document.getElementById(Gridctrlstr+"txt_PONO_id");
            txtPOID=document.getElementById(Gridctrlstr+"txt_POID");
            txtPartnumberidno=document.getElementById(Gridctrlstr+"DDL_PNNO_id");
            txtPartnumber=document.getElementById(Gridctrlstr+"DDL_PN_txtsearch");
            txtPartnumberid=document.getElementById(Gridctrlstr+"DDL_PN_id");
            txtItem=document.getElementById(Gridctrlstr+"txt_Item_txtsearch");
            txtItem_Id=document.getElementById(Gridctrlstr+"txt_Item_id");
            txtItem=document.getElementById(Gridctrlstr+"txt_Item");
            txtItemId = document.getElementById(Gridctrlstr + "txt_Itemid");
            txtRate=document.getElementById(Gridctrlstr+"txt_Rate");
            txtQty=document.getElementById(Gridctrlstr+"txt_Qty");
            txtuom=document.getElementById(Gridctrlstr+"DDL_uom_txtsearch");
            txtuom_Id=document.getElementById(Gridctrlstr+"DDL_uom_id");
            txtuomid=document.getElementById(Gridctrlstr+"txt_uomid");
            txtAmount=document.getElementById(Gridctrlstr+"txt_Amount");
            txt_EnterableQty=document.getElementById(Gridctrlstr+"txt_EnterableQty");
            txt_ChangeIndex=document.getElementById(ctrlSecondstr2+"txtChangeIndex");
            hidqtyoverridable=document.getElementById(PagectrlBasestr+"hidqtyoverridable");
            txtCurrentQty=document.getElementById(Gridctrlstr+"txt_CurrentQty");
            txt_BaseUomScale=document.getElementById(Gridctrlstr+"txt_BaseUomScale");
            btn_PartNumber=document.getElementById(Gridctrlstr+"btn_Itm");
            btn_PONO=document.getElementById(Gridctrlstr+"btn_PONO");
            txt_CR = document.getElementById(Gridctrlstr+"txt_CR");
            txt_DelFlg= document.getElementById(Gridctrlstr+"txt_DelFlg");
            hidreateoverride=document.getElementById(PagectrlBasestr+"hidreateoverride");
            txtPODate=document.getElementById(Gridctrlstr+"txt_PODate");
            txt_UomScale=document.getElementById(Gridctrlstr+"txt_UomScale");
            txtBaseRate=document.getElementById(Gridctrlstr+"txt_BaseRate");
            txtBaseQty=document.getElementById(Gridctrlstr+"txt_BaseQty");
            txtBaseuom=document.getElementById(Gridctrlstr+"txt_Baseuom");
            txtBaseuomid=document.getElementById(Gridctrlstr+"txt_Baseuomid");
            txt_Packing=document.getElementById(Gridctrlstr+"txt_Packing");     
            txt_SerialNoType=document.getElementById(Gridctrlstr+"txt_SerialNoType");
            txt_SerialNoName=document.getElementById(Gridctrlstr+"txt_SerialNoName");
            txtPODetailId=document.getElementById(Gridctrlstr+"txt_PODetailId"); 
            hid_RowEdit=document.getElementById(ctrlBasestr+"hid_RowEdit");
            hid_RowStatus=document.getElementById(ctrlBasestr+"hid_RowStatus");
            HidSerialType=document.getElementById(ctrlBasestr+"HidSerialType");
            HidSerialFlag=document.getElementById(ctrlBasestr+"HidSerialFlag");
            HidPOQty=document.getElementById(ctrlBasestr+"HidPOQty");
            HidPOPack=document.getElementById(ctrlBasestr+"HidPOPack");
            HidPOScale=document.getElementById(ctrlBasestr+"HidPOScale");
            pnlSerialNo=document.getElementById(ctrlBasestr+"pnlSerialNo");
            grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
            HidAllowedPOQty=document.getElementById(ctrlBasestr+"HidAllowedPOQty");
            HidPackCount=document.getElementById(ctrlBasestr+"HidPackCount");
            HidItemID=document.getElementById(ctrlBasestr+"HidItemID");
            HidPODetailID=document.getElementById(ctrlBasestr+"HidPODetailID");
             // -- New Part Number Related Ctrl -- //    
            
            pnlPartNumber = document.getElementById(PagectrlBasestr + "pnlPartNumber");
            lblItems = document.getElementById(PagectrlBasestr + "lblItems");
            lblItemStock = document.getElementById(PagectrlBasestr + "lblItemStock");
            hidNewItemID = document.getElementById(PagectrlBasestr + "hidNewItemID");
            hidNewPartNumber = document.getElementById(PagectrlBasestr + "hidNewPartNumber");
            hidOLDItemID = document.getElementById(PagectrlBasestr + "hidOLDItemID");
            hidOLDPartNumber = document.getElementById(PagectrlBasestr + "hidOLDPartNumber");
            hidStockFlag = document.getElementById(PagectrlBasestr + "hidStockFlag");
            btnCancel = document.getElementById(PagectrlBasestr + "btnCancel");
            btnOk = document.getElementById(PagectrlBasestr + "btnOk");
            // -- New Part Number Related Ctrl -- //              
            HidPartNumber=document.getElementById(ctrlBasestr+"HidPartNumber");
 }
     
     
   function fnOpenPopUp(flag)
     {      
        if(flag==1)
         {
            txt_Date=document.getElementById(PagectrlBasestr+"txtDate");
            if(trimAll(txt_Date.value)=="")
            {
                alert("Enter Valid DC Date");
                return false;
            }
            fnPageElements()
            fnElements()
            if(txt_SupplierID.value == "" )
            {
                alert("Enter Supplier");
                usrctrlSupplier_txtsearch.focus();
                return false;
            }
           if(trimAll(txtPOID.value)=="")
            { 
                if(trimAll(hidMultiUomController.value)=="1")
                    window.open("../Search/GN_POSearchDCP_UsrCtrl.aspx?dtnm=SessDC&tgnm=sr_PurchaseOrder_DC1&dtfieldnm=POItem_PODetailId_Id&pkfieldnm=IA21__purchASeorderdetailid&uomscale=IA09__uomscale&supid=" + txt_SupplierID.value + "&pono=" + txt_PONO.value + "&GUID=" + hidSessionId.value);
                else
                    window.open("../Search/GN_POSearchDCP_UsrCtrl.aspx?dtnm=SessDC&tgnm=sr_PurchaseOrder_DC&dtfieldnm=POItem_PODetailId_Id&pkfieldnm=IA21__purchASeorderdetailid&uomscale=IA09__uomscale&supid=" + txt_SupplierID.value + "&pono=" + txt_PONO.value + "&GUID=" + hidSessionId.value);
//                   
            }
          else
            {
               if(trimAll(hidMultiUomController.value)=="1")
                   window.open("../Search/GN_POSearchDCP_UsrCtrl.aspx?dtnm=SessDC&tgnm=sr_PurchaseOrder_DC1&dtfieldnm=POItem_PODetailId_Id&pkfieldnm=IA21__purchASeorderdetailid&uomscale=IA09__uomscale&supid=" + txt_SupplierID.value + "&pono=" + txt_PONO.value + "&POId=" + txtPOID.value + "&GUID=" + hidSessionId.value);
                else
                   window.open("../Search/GN_POSearchDCP_UsrCtrl.aspx?dtnm=SessDC&tgnm=sr_PurchaseOrder_DC&dtfieldnm=POItem_PODetailId_Id&pkfieldnm=IA21__purchASeorderdetailid&uomscale=IA09__uomscale&supid=" + txt_SupplierID.value + "&pono=" + txt_PONO.value + "&POId=" + txtPOID.value + "&GUID=" + hidSessionId.value);
            }         
         }
        if(flag==2)
         {
            txt_Date=document.getElementById(PagectrlBasestr+"txtDate");
            if(trimAll(txt_Date.value)=="")
            {
                alert("Enter Valid DC Date");
                return false;
            }
            if(trimAll(txtItemId.value)=="")
               window.open("../Search/GN_DCPItemSearch.aspx?DtNm=SessDC&DetailFieldNm=DCPurDetailId&chkRQ=1&ModIndex=1&Dt="+txt_Date.value);
            else
               window.open("../Masters/Item.aspx?id="+txtItemId.value+"&popup=1");
         }
     }     
        
    function fnGridValidate()
        {            
            var strerrmsg="";
            fnElements();
            fnPageElements();
            fnGridBtnCtrl(false, pageCtrlStr);

            if(txt_SupplierID.value == "" )
            {
            alert("Enter Supplier");
            usrctrlSupplier_txtsearch.focus();
            fnGridBtnCtrl(true, pageCtrlStr);
            return false;
            }

            if (cboAgainst.value == "2")
            {

            if(trimAll(txt_PONOID.value)=="") 
            strerrmsg+="Purchase Order Number\n"; 

            if(txtPartnumberidno.value=="")
            strerrmsg+="Part Number\n";
            }
            if(trimAll(txtItem_Id.value)=="") 
            strerrmsg+="Item \n";
            
            if (cboAgainst.value == "1")
            {
            if(trimAll(txtPartnumberid.value)=="") 
            strerrmsg+="Part Number\n";

            txt_PONO.value = "0"
            txtPOID.value = "0"

            }	   

            fnreplacezero(txtQty);
            if(fnIsValidNumber(txtQty.value)==false)
            txtQty.value="";

            if(fnIsValidNumber(txtRate.value)==false)
            txtRate.value="";

            if(trimAll(txtRate.value)=="")  
            strerrmsg+="Rate\n"; 

            if(txtuom_Id.value=="")
            strerrmsg+="UOM\n"; 
            
            if(fnIsValidNumber(txtQty.value)==false)
            txtQty.value="";

            if(trimAll(txtQty.value)=="") 
            strerrmsg+="Qty\n";

            if(trimAll(txtQty.value)!="") 
            if(trimAll(txtQty.value)=="0")   
            strerrmsg+="Qty Should be greater than zero\n";
            var lblMsg=document.getElementById("lblmsg");
            lblMsg.innerText="";            
             
            
//            if((txt_Packing.value=="" || txt_Packing.value=="0") && (txt_SerialNoType.value!="0"))
//                strerrmsg+="pkg\n";

            if(txt_SerialNoType.value!="0")
            {
             if(trimAll(HidSerialFlag.value)!="1")
                strerrmsg+="Serial Number details\n";
            }

            if ((grdSerialNo!= null) && (txt_SerialNoType.value!="0"))
            {

             for(inti=0;inti<=grdSerialNo.rows.length-2;inti++)
             {
              if((inti + 2) < 10)
               strPrefix = "grdSerialNo_ctl0";
              else
               strPrefix="grdSerialNo_ctl";

               txtSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtSerialNo"); 
               txt_SnoQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtQuantity");
  
               if(trimAll(txtSerialNo.value)=="")
                 strerrmsg+= "SerialNo should not be Empty \n";

               if(trimAll(txt_SnoQty.value)=="")
                 strerrmsg+= "Quantity should not be Empty \n";

               if (strerrmsg != "")
               {
                 alert("Enter Valid Data for \n"+ strerrmsg);
                 fnGridBtnCtrl(true, pageCtrlStr);
                 return false;
               }
              }
            }
//            if(txt_Packing.value == "")
//               strerrmsg+="Pkg value";               

            if(trimAll(txt_SerialNoType.value)!="0")
            {
             if(parseFloat(txtQty.value) != parseFloat(HidAllowedPOQty.value))
               strerrmsg+="Qty must be match with SerialNo Qty\n";

//             if(trimAll(txt_SerialNoType.value)=="2")
//             { 
               if(parseFloat(trimAll(txt_Packing.value))!=parseFloat(trimAll(HidPOPack.value)))
                  strerrmsg+="Pkg must be match with SerialNo Pkg\n"; 
//             }
            }

            if(trimAll(hidMultiUomController.value)=="1")
             {
                 
                if(fnIsValidNumber(txtBaseQty.value)==false)
                  txtBaseQty.value="";

                if(fnIsValidNumber(txtBaseRate.value)==false)
                  txtBaseRate.value="";
                    
                if(trimAll(txtBaseuom.value)=="") 
                    strerrmsg+="Base UOM\n";
                 
               if(trimAll(txtBaseQty.value)==""|| parseFloat(txtBaseQty.value)==0)  
                  strerrmsg+="Base Qty\n";
               
               if(trimAll(txtBaseRate.value)==""|| parseFloat(txtBaseRate.value)==0)  
                 strerrmsg+="Base Rate\n";    
             }

            if(strerrmsg!="")
            {
            alert("Enter Valid Data for.\n" +strerrmsg);
            fnGridBtnCtrl(true, pageCtrlStr);            
            return false;
            }
            else
            {

            fnTruncateDecimal(txtAmount);
            fnTruncateDecimal(txtRate);
            
            if(parseFloat(txtQty.value)!=0)
               txtQty.value=custRound(txtQty.value,txt_UomScale.value);
            if(parseFloat(txtRate.value)!=0)
               txtRate.value=custRound(txtRate.value,2);
            
            if(parseFloat(txtBaseQty.value)!=0)
               txtBaseQty.value=custRound(txtBaseQty.value,txt_BaseUomScale.value);
            if(parseFloat(txtBaseRate.value)!=0)
               txtBaseRate.value=custRound(txtBaseRate.value,2);
            HidAllowedPOQty.value = "";
            HidSerialFlag.value = "";            
            return true;

        }
    }
        
        function fnDeleteAlert()
        {
        
            fnElements();
            if(txt_DelFlg.value="1")
            {
                alert("This item is Referred");
                return false;
            
            }
        
        }
        
    function fnChange(cFlag)
    {
        var strerrmsg="";
        fnElements();
        fnPageElements();
        if(trimAll(txtRate.value)=="") 
        txtRate.value=0

        if(fnIsValidNumber(txtQty.value)==false)
        txtQty.value="";                                       
        if(trimAll(txtQty.value)=="") 
        txtQty.value=0
        
         if(cFlag=="2")
             {
               if(txtuomid.value != txtBaseuomid.value)
                {
                    txtBaseQty.disabled=false;
                    txtBaseQty.value=0;
                }
               else
                {
                   txtBaseQty.disabled=true;
                   txtBaseQty.value=custRound(txtQty.value,txt_BaseUomScale.value);
                   fnreplacezero(txtBaseQty);
                }
             }  
             
        txtRate.value=custRound(txtRate.value,2);   

        if(parseFloat(txtQty.value)!=0)
        txtQty.value=custRound(txtQty.value,txt_UomScale.value);
        txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);

        txtAmount.value =custRound(txtAmount.value,2);   

        fnTruncateDecimal(txtAmount);
        fnTruncateDecimal(txtRate);

        fnTruncateDecimal(txtAmount);
        fnTruncateDecimal(txtRate);

        txtAmount.value=custRound(txtAmount.value,2);  
        txtRate.value=custRound(txtRate.value,2);

         if(txtuomid.value != txtBaseuomid.value)
                {   
                 if(parseFloat(txtBaseQty.value)>0)
                  {
                    txtBaseQty.value=custRound(txtBaseQty.value,txt_BaseUomScale.value);
                    txtBaseRate.value=txtAmount.value/txtBaseQty.value;
                    txtBaseRate.value=custRound(txtBaseRate.value,RatePrecision);
                    fnreplacezero(txtBaseRate);
                  }
                 else
                  {
                    txtBaseRate.value=0;
                  }  
                }
               else
                {   
                   txtBaseRate.value=custRound(txtRate.value,RatePrecision);
                   fnreplacezero(txtBaseRate);
                }
            
        fnreplacezero(txtAmount);
        fnreplacezero(txtQty);  


        if(strerrmsg!="")
        {
            alert("Enter Valid Data for.\n" +strerrmsg);
            return false;
        }
        else
        {
            if(cFlag=="1")
            {
            txt_CR.value="3";
            ctrlColor();
            }
            return true;
        }
    } 
                
                
          function fnSelectItem(selIndex)
    {
              
                fnPageElements()
                fnElements();
                txt_ChangeIndex.value=selIndex;
                //if(trimAll(txtPOID.value)=="")
                if(selIndex==1)
                    {
                        if(trimAll(txt_PONOID.value)=="")
                        {  
                        alert("Enter PO Number");
                        return false;
                    }
                else
                   {
                       txtPOID.value=txt_PONOID.value;
//                      return true;
                   }
                }

                if(selIndex==2)
                    {
                        if(trimAll(txt_PONOID.value)=="")
                        {  
                        alert("Enter PO Number");
                        return false;
                        }
                        if(txtPartnumberidno.value=="")
                        {  
                        alert("Part Number");
                        return false;
                        }
                        // Nathan                             
                        //                                var PONOID = txt_PONO.value;
                        //                                var PONOIDCode=PONOID.split("/")
                        //                                txt_PONO.value=PONOIDCode[0];
                        // Nathan 

                        DCPurchaseService.GetPOItem_ItemsData(txtPartnumberidno.value, txt_SupplierID.value , hiddc.value,fnAgPOResult)
                    }
                if(selIndex==3)
                    {
                    if(trimAll(txtPartnumberid.value)=="")
                    {  
                    alert("Enter Part Number");
                    return false;
                    }
                    var itemdet = document.getElementById(Gridctrlstr+"DDL_PN_txtsearch").value
                    var itemcode = itemdet.split(",")
                    DCPurchaseService.GetItemsData(itemcode[0], txt_Date.value,fnpoitemsresult)
                    
                    // -- New Part Number Related Ctrl -- //            
                    var Itemcode = new Array();
                    var strtxt=txtPartnumber.value;
                    Itemcode = strtxt.split(",");
                    if (Itemcode.length > 1) {
                        //                    txtPartnumber.value = Itemcode[0];
                        if (Itemcode[2] == txtPartnumberid.value) {
                            DCPurchaseService.GetItemsData(itemcode[0], txt_Date.value, fnpoitemsresult)
                        }
                        else {
                            var strParam = "";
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
                
                if(selIndex==4)
                {
                    
                        if(trimAll(txtuom_Id.value)=="")
                            {  
                                alert("Enter UOM");
                                return false;
                            }
                            else 
                            {
                             var Itemid = new Array();
                             var strtxt=txtuom_Id.value;
                             Itemid = strtxt.split(",");
                             if (Itemid.length > 1) {
                                 document.getElementById(Gridctrlstr + "DDL_uom_txtsearch").value = txtuom.value;
                                 document.getElementById(Gridctrlstr + "DDL_uom_id").value = Itemid[0];
                                 document.getElementById(Gridctrlstr + "txt_uomid").value = Itemid[0];
                                 document.getElementById(Gridctrlstr + "txt_UomScale").value = Itemid[1];
                             }
                            }
                            if(txtuomid.value != txtBaseuomid.value)
                            {
                            txtBaseQty.disabled=false;
//                            txt_BaseRate.disabled=false;
                            txtBaseQty.value="0";
                            txtBaseRate.value="0";
                            }
                            else
                            {                             
                              txtBaseQty.value=custRound(txtQty.value,txt_BaseUomScale.value);
                              txtBaseRate.value=txtRate.value;
                              txtBaseQty.disabled=true;
                            }
                    }
                    if(selIndex==5)
                    {
                        if (cboAgainst.value =="1")
                        {
                              var Itemcode = new Array();
                              var itemdet = document.getElementById(Gridctrlstr+"txt_Item_txtsearch").value
                              var itemcode = itemdet.split(",")
                              txtPartnumberid.value=txtItem_Id.value;
                              DCPurchaseService.GetItemsData(itemcode[1], txt_Date.value,fnpoitemsresult)
                              
                             
                    
//                            if(trimAll(txtItem_Id.value)=="")
//                            {  
//                            alert("Enter ItemName");
//                            return false;
//                            }
//                            var itemdet = document.getElementById(Gridctrlstr+"txt_Item_txtsearch").value
//                            var itemcode = itemdet.split(",")
//                            txtItem.value = itemcode[0];
//                            txtPartnumberidno.value=itemcode[1];
//                            txtPartnumberid.value=txtItem_Id.value;
//                            DCPurchaseService.GetItemsData(itemcode[1], txt_Date.value,fnpoitemsresult)
                        }
                        else
                        {
                        if(trimAll(txt_PONOID.value)=="")
                        {  
                        alert("Enter PO Number");
                        return false;
                        }
                        if(txtItem_Id.value=="")
                        {  
                        alert("ItemName");
                        return false;
                        }
                        var itemdet = document.getElementById(Gridctrlstr+"txt_Item_txtsearch").value
                        var itemcode = itemdet.split(",")
                        if (itemcode.length > 1) {
                            //txtItem.value = itemcode[0];
                            txtPartnumberidno.value = itemcode[1];
                            DCPurchaseService.GetPOItem_ItemsData(itemcode[2], txt_SupplierID.value, hiddc.value, fnAgPOResult)
                        }
                        } 
                    }
            }

function fnpoitemsresult(result)
{

    fnPageElements()
    fnElements();    
    var det = result.split("^")

    if (det.length > 0)
    {
        
    fnTruncateDecimal(document.getElementById(Gridctrlstr+"txt_Amount"));
    fnTruncateDecimal(document.getElementById(Gridctrlstr+"txt_Rate"));
    fnTruncateDecimal(document.getElementById(Gridctrlstr+"txt_Qty"));
    
    if(hidreateoverride.value=="0")
    {       
        document.getElementById(Gridctrlstr+"txt_Rate").disabled=true;       
        document.getElementById(Gridctrlstr+"txt_Rate").className="txtbox_bold";
    } 
    else
    {       
        document.getElementById(Gridctrlstr+"txt_Rate").disabled=false;        
        document.getElementById(Gridctrlstr+"txt_Rate").className="txtbox";
    }
    if (hidqtyoverridable.value == "0") {
        document.getElementById(Gridctrlstr + "txt_Qty").disabled = true;
        document.getElementById(Gridctrlstr + "txt_Qty").className = "txtbox_bold";
    }
    else {
        document.getElementById(Gridctrlstr + "txt_Qty").disabled = false;
        document.getElementById(Gridctrlstr + "txt_Qty").className = "txtbox";
    }
        if(document.getElementById(Gridctrlstr+"txt_PONO_id").value =="")
        document.getElementById(Gridctrlstr+"txt_PONO_id").value=0;
        
        document.getElementById(Gridctrlstr+"txt_POID").value=det[1];             
        document.getElementById(Gridctrlstr+"DDL_PNNO_txtsearch").value=det[2];             
        document.getElementById(Gridctrlstr+"txt_POItem_PODetailId").value=det[3];
        
        var strpn = det[2].split(",")
        document.getElementById(Gridctrlstr+"DDL_PN_txtsearch").value=strpn[0];
        document.getElementById(Gridctrlstr+"txt_Itemid").value=det[5];           
        document.getElementById(Gridctrlstr+"txt_Item_id").value=det[5];
        document.getElementById(Gridctrlstr+"txt_Item_txtsearch").value=det[6];             
        document.getElementById(Gridctrlstr+"txt_DCPurDetailId").value=0;    
        document.getElementById(Gridctrlstr+"txt_Rate").value=det[8];             
        document.getElementById(Gridctrlstr+"txt_BaseRate").value=det[8];             

        document.getElementById(Gridctrlstr+"txt_Qty").value=det[9]; 
        document.getElementById(Gridctrlstr+"txt_BaseQty").value=det[9]; 
                             
        document.getElementById(Gridctrlstr+"DDL_uom_txtsearch").value=det[10];
        document.getElementById(Gridctrlstr+"txt_Baseuom").value=det[18];
        
        document.getElementById(Gridctrlstr+"DDL_uom_id").value=det[11];
        document.getElementById(Gridctrlstr+"txt_uomid").value=det[11];            
        document.getElementById(Gridctrlstr+"txt_Baseuomid").value=det[16];            
        
        document.getElementById(Gridctrlstr+"txt_Amount").value=det[12];           
        document.getElementById(Gridctrlstr+"txt_UomScale").value=det[13];            
        document.getElementById(Gridctrlstr+"txt_BaseUomScale").value=det[17];            
        
        document.getElementById(Gridctrlstr+"txt_DelFlg").value=det[14];           
        document.getElementById(Gridctrlstr+"txt_CR").value=det[15];  
        //document.getElementById(Gridctrlstr+"txt_PODate").value=det[16]        

        document.getElementById(Gridctrlstr+"txt_Packing").value=det[19];
        document.getElementById(Gridctrlstr+"txt_SerialNoType").value=det[20];
        document.getElementById(Gridctrlstr+"txt_SerialNoName").value=det[21];
        
        HidSerialType.value=det[20];
        
        hid_RowStatus.value="0";
     }

    fnTruncateDecimal(document.getElementById(Gridctrlstr+"txt_Amount"));
    fnTruncateDecimal(document.getElementById(Gridctrlstr+"txt_Rate"));
    fnTruncateDecimal(document.getElementById(Gridctrlstr+"txt_Qty"));
    
    
    
    document.getElementById(Gridctrlstr+"txt_Rate").value =custRound(document.getElementById(Gridctrlstr+"txt_Rate").value,2)
    document.getElementById(Gridctrlstr+"txt_Qty").value = custRound(document.getElementById(Gridctrlstr+"txt_Qty").value,document.getElementById(Gridctrlstr+"txt_UomScale").value)
    
    var rt=document.getElementById(Gridctrlstr+"txt_Rate").value
    var qt=document.getElementById(Gridctrlstr+"txt_Qty").value 
    var amt = parseFloat(rt)*parseFloat(qt)
    document.getElementById(Gridctrlstr+"txt_Amount").value = custRound(String(amt),2)
    
    fnreplacezero(document.getElementById(Gridctrlstr+"txt_Amount"));
    fnreplacezero(document.getElementById(Gridctrlstr+"txt_Rate"));
    fnreplacezero(document.getElementById(Gridctrlstr+"txt_Qty"));

    fncolorgrid()
}


function fnAgPOResult(result)
{    
    fnPageElements()
    fnElements();
    
    var det = result.split("^")

    if (det.length > 0)
    {
        
    fnTruncateDecimal(document.getElementById(Gridctrlstr+"txt_Amount"));
    fnTruncateDecimal(document.getElementById(Gridctrlstr+"txt_Rate"));
    fnTruncateDecimal(document.getElementById(Gridctrlstr+"txt_Qty"));
    
    
    if(hidreateoverride.value=="0")
    {       
        document.getElementById(Gridctrlstr+"txt_Rate").disabled=true;       
        document.getElementById(Gridctrlstr+"txt_Rate").className="txtbox_bold";
    } 
    else
    {       
        document.getElementById(Gridctrlstr+"txt_Rate").disabled=false;        
        document.getElementById(Gridctrlstr+"txt_Rate").className="txtbox";
        
    }
    if (hidqtyoverridable.value == "0") {
        document.getElementById(Gridctrlstr + "txt_Qty").disabled = true;
        document.getElementById(Gridctrlstr + "txt_Qty").className = "txtbox_bold";
    }
    else {
        document.getElementById(Gridctrlstr + "txt_Qty").disabled = false;
        document.getElementById(Gridctrlstr + "txt_Qty").className = "txtbox";

    }
        if(document.getElementById(Gridctrlstr+"txt_PONO_id").value =="")
        document.getElementById(Gridctrlstr+"txt_PONO_id").value=0;
        
        document.getElementById(Gridctrlstr+"txt_POID").value=det[1];             
        document.getElementById(Gridctrlstr+"DDL_PNNO_txtsearch").value=det[2];             
        document.getElementById(Gridctrlstr+"txt_POItem_PODetailId").value=det[3];
        
        var strpn = det[2].split(",")
        document.getElementById(Gridctrlstr+"DDL_PN_txtsearch").value=strpn[0];
                       
        document.getElementById(Gridctrlstr+"txt_Itemid").value=det[5]; 
        document.getElementById(Gridctrlstr+"txt_Item_id").value=det[5];           
        document.getElementById(Gridctrlstr+"txt_Item_txtsearch").value=det[6];             
        document.getElementById(Gridctrlstr+"txt_DCPurDetailId").value=0;    
        document.getElementById(Gridctrlstr+"txt_Rate").value=det[8];             
        
        document.getElementById(Gridctrlstr+"txt_Qty").value=det[10]; 
                             
        document.getElementById(Gridctrlstr+"DDL_uom_txtsearch").value=det[12];
        document.getElementById(Gridctrlstr+"txt_Baseuom").value=det[13];
        
        document.getElementById(Gridctrlstr+"DDL_uom_id").value=det[14];
        document.getElementById(Gridctrlstr+"txt_uomid").value=det[14];            
        document.getElementById(Gridctrlstr+"txt_Baseuomid").value=det[15];            
        
        document.getElementById(Gridctrlstr+"txt_Amount").value=det[16];           
        document.getElementById(Gridctrlstr+"txt_UomScale").value=det[17];            
        document.getElementById(Gridctrlstr+"txt_BaseUomScale").value=det[18];
        
         if(det[15]==det[14])
             {
              document.getElementById(Gridctrlstr+"txt_BaseQty").disabled=true;
              document.getElementById(Gridctrlstr+"txt_BaseQty").value=det[10];
             }
           else
             {
               document.getElementById(Gridctrlstr+"txt_BaseQty").disabled=false; 
               document.getElementById(Gridctrlstr+"txt_BaseQty").value=det[11];
             }  
             
        document.getElementById(Gridctrlstr+"txt_DelFlg").value=det[19];
        document.getElementById(Gridctrlstr+"txt_CR").value=det[20];
        document.getElementById(Gridctrlstr+"txt_Packing").value=det[24];
        document.getElementById(Gridctrlstr+"txt_SerialNoType").value=det[25];
        document.getElementById(Gridctrlstr+"txt_SerialNoName").value=det[26];
        document.getElementById(Gridctrlstr+"txt_PODetailId").value=det[27];
         //document.getElementById(Gridctrlstr+"txt_PODate").value=det[21]                 
       // document.getElementById(Gridctrlstr+"txt_PODetailId").value=det[28];   
        HidSerialType.value=det[25];
        
        hid_RowStatus.value="0";  
     }
           
    fnTruncateDecimal(document.getElementById(Gridctrlstr+"txt_Amount"));
    fnTruncateDecimal(document.getElementById(Gridctrlstr+"txt_Rate"));
    fnTruncateDecimal(document.getElementById(Gridctrlstr+"txt_Qty"));
    
    document.getElementById(Gridctrlstr+"txt_Rate").value =custRound(document.getElementById(Gridctrlstr+"txt_Rate").value,2)
    document.getElementById(Gridctrlstr+"txt_Qty").value = custRound(document.getElementById(Gridctrlstr+"txt_Qty").value,document.getElementById(Gridctrlstr+"txt_UomScale").value)
    document.getElementById(Gridctrlstr+"txt_BaseQty").value = custRound(document.getElementById(Gridctrlstr+"txt_BaseQty").value,document.getElementById(Gridctrlstr+"txt_BaseUomScale").value)
    
    var bqt=document.getElementById(Gridctrlstr+"txt_BaseQty").value
    var rt=document.getElementById(Gridctrlstr+"txt_Rate").value
    var qt=document.getElementById(Gridctrlstr+"txt_Qty").value 
    var amt = parseFloat(rt)*parseFloat(qt)
    if(parseFloat(bqt)>0)
      var brt=((parseFloat(rt)*parseFloat(qt))/parseFloat(bqt))
    else
      var brt=0  
    
    document.getElementById(Gridctrlstr+"txt_Amount").value = custRound(String(amt),2)
    document.getElementById(Gridctrlstr+"txt_BaseRate").value = custRound(String(brt),2)
    document.getElementById(Gridctrlstr+"txt_BaseRate").value =custRound(document.getElementById(Gridctrlstr+"txt_BaseRate").value,2)
    
    fnreplacezero(document.getElementById(Gridctrlstr+"txt_Amount"));
    fnreplacezero(document.getElementById(Gridctrlstr+"txt_Rate"));
    fnreplacezero(document.getElementById(Gridctrlstr+"txt_Qty"));
    fnreplacezero(document.getElementById(Gridctrlstr+"txt_BaseRate"));
    fnreplacezero(document.getElementById(Gridctrlstr+"txt_BaseQty"));

    fncolorgrid()
}



   function ctrlColor()
{
       
                fnPageElements()
                fnElements();
                var rateover = document.getElementById(PagectrlBasestr + "hidreateoverride");
                var Qtyover = document.getElementById(PagectrlBasestr + "hidqtyoverridable");
                
                if(txt_CR.value=="1" )
                {
                    txtRate.className=ItemRateCtrl;
                    
                    if(rateover.value=="1")
                        txtRate.disabled=false;
                    else
                        txtRate.disabled=true;
                }
                if(txt_CR.value=="3")
                {
                    txtRate.className=ChangedRateCtrl;
                    if(rateover.value=="1")
                        txtRate.disabled=false;
                    else
                        txtRate.disabled=true;
                }
                if(txt_CR.value=="2")
                {
                    txtRate.className=WithOutItemRateCtrl;
                    if(rateover.value=="1")
                        txtRate.disabled=false;
                    else
                        txtRate.disabled=true;
                }
                //if (Qtyover.value == "1")
                //    txtQty.disabled = false;
                //else
                //    txtQty.disabled = true;
            }
            
            function fncolorgrid()
            {
                fnPageElements()
                fnElements();
                gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                if (gv_ID!= null)
                {
                    for(i=0;i<gv_ID.rows.length;i++)
                    {            

                        if (gv_ID.rows[i].cells[20].innerText == "1")
                            gv_ID.rows[i].cells[11].className=ItemRate;

                        if (gv_ID.rows[i].cells[20].innerText == "2")
                            gv_ID.rows[i].cells[11].className=WithOutItemRate;

                        if (gv_ID.rows[i].cells[20].innerText == "3")
                            gv_ID.rows[i].cells[11].className=ChangedRate ;
                    }
                    ctrlColor();
                    txtRate.style.cssClass="grid_color";
                }
            }



function clearboxes()
{

    fnPageElements()
    fnElements();
   
        document.getElementById(Gridctrlstr+"txt_POID").value=""             
        document.getElementById(Gridctrlstr+"DDL_PNNO_txtsearch").value=""    
        document.getElementById(Gridctrlstr+"txt_POItem_PODetailId").value=""
        document.getElementById(Gridctrlstr+"DDL_PN_txtsearch").value=""      
        document.getElementById(Gridctrlstr+"txt_Itemid").value=""  
        document.getElementById(Gridctrlstr+"txt_Item_id").value=""         
        document.getElementById(Gridctrlstr+"txt_Item_txtsearch").value=""             
        document.getElementById(Gridctrlstr+"txt_DCPurDetailId").value=0    
        document.getElementById(Gridctrlstr+"txt_Rate").value=""         
        document.getElementById(Gridctrlstr+"txt_Qty").value=""              
        document.getElementById(Gridctrlstr+"DDL_uom_txtsearch").value=""  
        document.getElementById(Gridctrlstr+"DDL_uom_id").value=""  
        document.getElementById(Gridctrlstr+"txt_uomid").value=""  
        document.getElementById(Gridctrlstr+"txt_Amount").value=""           
        document.getElementById(Gridctrlstr+"txt_UomScale").value=""            
        document.getElementById(Gridctrlstr+"txt_DelFlg").value=""           
        document.getElementById(Gridctrlstr+"txt_CR").value="0"      
        document.getElementById(Gridctrlstr+"txt_BaseUomScale").value=""
        document.getElementById(Gridctrlstr+"txt_BaseRate").value=""
        document.getElementById(Gridctrlstr+"txt_BaseQty").value=""
        document.getElementById(Gridctrlstr+"txt_Baseuom").value=""
        document.getElementById(Gridctrlstr+"txt_Baseuomid").value=""
        txt_Packing.value="0";
        txt_SerialNoType.value="0";
        txt_SerialNoName.value="";
        hid_RowStatus.value="0";
 }

function validatepono()
{

    fnElements()
    fnPageElements()
    
    if(document.getElementById(PagectrlBasestr+"usrctrlSupplier_id").value=="")
     {
        alert("Enter Supplier");
        document.getElementById(PagectrlBasestr+"usrctrlSupplier_txtsearch").focus();
        return false;
     }
    else
     {
        document.getElementById(Gridctrlstr+"txt_PONO_webfnparam").value = "," + txt_SupplierID.value + "," + hiddc.value + ",'" + txt_Date.value + "'"
        return true;
     }
}


function validatepartnumberno(poIndex)
{
fnElements()
    fnPageElements()
//    if(trimAll(txt_PONOID.value)=="")
//    {  
//        alert("Enter PO Number");
//        document.getElementById(Gridctrlstr+"txt_PONO_txtsearch").focus();
//        return false;
//    }
   
    if(poIndex=="1")
    {
        document.getElementById(Gridctrlstr+"DDL_PNNO_webfnparam").value = ",'" + txt_PONO.value + "'," + txt_SupplierID.value + "," + hiddc.value
        // txt_PONO.disabled=true;
        return true;
    }
    if(poIndex=="2")
    {
    document.getElementById(Gridctrlstr+"txt_Item_webfnparam").value = ",'" + txt_PONO.value + "'," + txt_SupplierID.value + "," + hiddc.value + "," + cboAgainst.value
    return true;
    }
    

}


function validatepartnumber()
{
    fnElements()
    fnPageElements()
    
    if(txt_Date.value=="")
    {
        alert("Enter Date");        
        return false;    
    }
    
    if(document.getElementById(PagectrlBasestr+"usrctrlSupplier_id").value=="")
    {
        alert("Enter Supplier");
        usrctrlSupplier_txtsearch.focus();
        return false;
    }
    
   // document.getElementById(Gridctrlstr+"DDL_PN_webfnparam").value = "," + txt_Date.value     
    return true;
}




function fnFormatGrid()
        {
        
            var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
              var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
      
              if(trimAll(hid_GridFormat.value)!="")
              {
                var strData =hid_GridFormat.value; 
                fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
              }
              
              fnaggrid();
              assigndate();
               var hidActiveCtrlColorReQ =document.getElementById(PagectrlBasestr +"FocusColoring1_hid_ActiveCtrlColorReQ");
               if(hidActiveCtrlColorReQ.value=="1")
                fn_SetCtrlColors();
                fncolorgrid();
                ctrlColor();
                fnload(1);
                
//                txtRate.onchange=function(){ fnPageElements();
//                fnElements();txt_CR.value=="3" ;ctrlColor();fnChange()}
        }
        
        
function assigndate()
 {
    fnElements();
    fnPageElements();
    
    
    if(bolformreset == true )
    {
        txt_Date.value = hid_Date.value;
        //txt_SuppDate.value =hid_Date.value;
        
    }
    bolformreset = false;
 }
 
 
        function fnvalidateUOM()
        {
            var strerrmsg="";
            fnElements();
            fnPageElements();
            
            if(document.getElementById(PagectrlBasestr+"usrctrlSupplier_id").value=="")
                strerrmsg+="Supplier Name\n";
        

            if(strerrmsg!="")
            {
                document.getElementById(PagectrlBasestr+"usrctrlSupplier_txtsearch").focus();
                alert("Enter Valid Data for.\n" +strerrmsg);
                document.getElementById(PagectrlBasestr+"usrctrlSupplier_txtsearch").value="";
                return false;
            }
            else
            {
                txt_Param=document.getElementById(Gridctrlstr+"DDL_uom_webfnparam");
                txt_Param.value=",'" + txtItemId.value + "'"
                return true;
            }   
        }
 

function fnPacking()
{
    fnElements();
    if(trimAll(txt_Packing.value)=="0")
        txt_Packing.value="";

    if(trimAll(txt_Packing.value)!="")
        txt_Packing.value=parseInt(txt_Packing.value);

    if(fnIsValidNumber(txt_Packing.value)==false)
        txt_Packing.value="";
}

function fnSerialnoPopup()
{    
    fnElements();
    var strerrmsg = "";
    if(trimAll(txt_Packing.value)=="0")
        txt_Packing.value="";

    if(trimAll(txtQty.value)=="0")
        txtQty.value="";
     
    if (cboAgainst.value == "2")
    {
        if(trimAll(txt_PONOID.value)=="") 
            strerrmsg+="Purchase Order Number\n"; 

        if(txtPartnumberidno.value=="")
            strerrmsg+="Part Number\n";  
    }

    if (cboAgainst.value == "1")
    {
        if(trimAll(txtPartnumberid.value)=="") 
            strerrmsg+="Part Number\n";
    }

    if(trimAll(txtQty.value)=="")
        strerrmsg+="Quantity \n";                   

    if(trimAll(txt_Packing.value)=="")
        strerrmsg+="Packing \n";                   
    else
    {        
     if(fnIsValidNumber(txt_Packing.value)==false)
         strerrmsg+="Packing \n";
     else
       {
          if(trimAll(txt_SerialNoType.value)!=0)
           {
             if(trimAll(txt_SerialNoType.value)==2)
              {
               if(parseFloat(trimAll(txt_Packing.value))<=0)
                strerrmsg+="Packing \n";
              }               
           }
       }    
    }  
        
    if(trimAll(txt_SerialNoType.value)=="0")
        strerrmsg+="This Item not valid for Serial No \n";

    if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        return false;
    }
    else
    {
        HidPOQty.value=txtQty.value;
        HidPOPack.value=txt_Packing.value;
//        HidPOScale.value=txtUOMScale.value;
        HidItemID.value=txtItemId.value;
        HidPartNumber.value=txtPartnumber.value;
        var POItemDetailId = txtPODetailId.value;
        var PODetailID = POItemDetailId.split(",")
        
        //HidPODetailID.value=PODetailID[0];
        HidPODetailID.value=txtPODetailId.value;
//        if(hid_RowStatus.value!="1")
//        {
//        window.showModalDialog("../General/SnoFileUploader.aspx?SessNam=DCPurSNoAry","#1","dialogHeight:200px; dialogWidth:300px;"+"edge: Raised; center: Yes;" + 
//                           "help: No; resizable: Yes; status: No;");
//         }                   
                           
        postBackHiddenField(ctrlBasestr+"HidSerialNo");
        return true;
    }
}


function fnSnoAdd()
{   
    fnElements();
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
        
        txtQty.value = txtSerialNoQty;
        txt_Packing.value = grdSerialNo.rows.length -1 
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
    
function fnSnoAfterQty()
{   
    fnElements();
    fnElements();
    txtQty.value=HidAllowedPOQty.value;
    txt_Packing.value=HidPackCount.value;
}
function fnSnoAddClear()
{
    pnlSerialNo=document.getElementById(ctrlBasestr+"pnlSerialNo");
    pnlSerialNo.style.display="none";
    postBackHiddenField(ctrlBasestr+"HidSNoSessionClear"); 
}
function fnBatch()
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
function fnPartnoSelect(flagIndex)
 {
    fnElements();
    if (flagIndex == 0) 
    {
           DCPurchaseService.GetItemsData(hidOLDPartNumber.value, txt_Date.value,fnpoitemsresult)
    }
    else if (flagIndex == 1) 
    {
        txtPartnumberid.value = hidNewItemID.value;
        txtPartnumber.value = hidNewPartNumber.value;
        fnCallWS("SearchList", hidNewItemID.value, "fnGetPartno", fndirectresultNew)
        //DCPurchaseService.GetItemsData(hidNewPartNumber.value, txt_Date.value,fnpoitemsresult)
    }
    pnlPartNumber.style.display = "none";
    hidNewItemID.value = "";
    hidNewPartNumber.value = "";
    hidOLDItemID.value = "";
    hidOLDPartNumber.value = "";
}
// -- New Part Number Related Ctrl -- //


function fndirectresultNew(result) {

    fnElements();
    lblItemStock.innerText = "";
    var stritemdet = result;
    var stritems = stritemdet.split("^");
    if (stritems.length != 0) {
        txtPartnumber.value = stritems[1];
        txtPartnumberid.value = stritems[0];
        fnSelectItem(3);
    }
}

