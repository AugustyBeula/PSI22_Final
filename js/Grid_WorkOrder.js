
var ctrlstr=masterctrl +"_" + contentholder+"_" + "grdWOItems" +"_";
var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "grdWOItems"+ "_"+"SECONDLEVEL" +"_";
var PageGridCtrl=masterctrl +"_" + contentholder+"_" + "grdWOItems"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_";

var txtGridSONO;
var txtGridSOID;
var txtGridSOID1;
var txtPartNumber;
var txtPartNumberID;
var txtItemID;
var txtItem_ID;
var txtBaseItemID;
var txtItem;
var txtGridDeliveryDate;
var txtQty;
var txtUOM;
var txtUOMID1;
var txtUOMID;
var txtBaseUOM;
var txtBaseUOMID;
var txtTransQty;
var txtUOMScale;
var txtSPGravity;
var txtGridCustomerID;
var txtPackingValue;
var txtSpec;
var btn_Item;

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

function fnGridElements()

{
    txtGridSONO = document.getElementById(PageGridCtrl + "txtGridSONO_txtsearch");
    txtGridSOID = document.getElementById(PageGridCtrl + "txtGridSONO_id");
    txtGridSOID1 = document.getElementById(PageGridCtrl + "txtSOID");
    txtPartNumber = document.getElementById(PageGridCtrl + "txtPartNumber_txtsearch");
    txtPartNumberID = document.getElementById(PageGridCtrl + "txtPartNumber_id");
    txtItemID = document.getElementById(PageGridCtrl + "txtItemid");
    txtItem = document.getElementById(PageGridCtrl + "txt_Item_txtsearch");
    txtItem_ID = document.getElementById(PageGridCtrl + "txt_Item_id");
    txtBaseItemID = document.getElementById(PageGridCtrl + "txtBaseItemid");
    txtUOM = document.getElementById(PageGridCtrl + "txtUOM_txtsearch");
    txtUOMID = document.getElementById(PageGridCtrl + "txtUOM_id");
    txtUOMID1 = document.getElementById(PageGridCtrl + "txtUOMId");
    txtGridDeliveryDate = document.getElementById(PageGridCtrl + "txtDeliveryDate");
    txtQty = document.getElementById(PageGridCtrl + "txtQty");
    txtBaseUOM = document.getElementById(PageGridCtrl + "txtBaseUOM");
    txtBaseUOMID = document.getElementById(PageGridCtrl + "txtBaseUOMID");
    txtTransQty = document.getElementById(PageGridCtrl + "txtTransQty");
    txtUOMScale = document.getElementById(PageGridCtrl + "txtUOMScale");
    txtSPGravity = document.getElementById(PageGridCtrl + "txtSPGravity");
    txtGridCustomerID = document.getElementById(PageGridCtrl + "txtCustomerID");
    txtSODetailId = document.getElementById(PageGridCtrl + "txtSODetailId");
    txtPackingValue = document.getElementById(PageGridCtrl + "txtPackingValue");
    txtSpec = document.getElementById(PageGridCtrl + "txtSpec");
    btn_Item = document.getElementById(PageGridCtrl+"btn_Item");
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

function fnValidateSONO_Grid()
{
    fnGridElements();
    fnElements();
    
    txt_Param=document.getElementById(PageGridCtrl + "txtGridSONO_webfnparam");
    if (txtCustomerID.value=="")
        txt_Param.value=",'" + txtDate.value + "',0";
    else
       txt_Param.value=",'" + txtDate.value + "'," + txtCustomerID.value;
       //txt_Param.value=",'" + txtDate.value + "'," + 0;
}

function fnValidatePartNumber(index)
{
    fnGridElements();
    fnElements();
    var strAgainst = cboAgainst.value;
    var strProperty ="";
     
    if(strAgainst == "2")
    {
        if(txtGridSONO.value=="0" || txtGridSONO.value=="")
        {
            alert("Enter Valid Data For SONO.");
            return false;
        }        
    }
    
    
    if(cboProperty.value != "-1")
       strProperty = cboProperty.value;   
        
    if(index=="1")
    {
    txt_Param = document.getElementById(PageGridCtrl + "txtPartNumber_webfnparam");
    if(txtCustomerID.value=="")
        txt_Param.value = ",'" + txtGridSONO.value + "',0," + strAgainst + ",'" + strProperty +"'";
    else
        txt_Param.value = ",'" + txtGridSONO.value + "'," + txtCustomerID.value + "," + strAgainst + ",'" + strProperty +"'";;
    }
    
    if(index=="2")
    {
    txt_Param = document.getElementById(PageGridCtrl + "txt_Item_webfnparam");
    if(txtCustomerID.value=="")
        txt_Param.value = ",'" + txtGridSONO.value + "',0," + strAgainst + ",'" + strProperty +"'";
    else
        txt_Param.value = ",'" + txtGridSONO.value + "'," + txtCustomerID.value + "," + strAgainst + ",'" + strProperty +"'";;
    }
    
    return true; 
}


function fnSelectItem(SelIndex)
{
    fnGridElements();
    fnElements();

  if(SelIndex==1)
    {
        if(txtGridSOID.value!="")
        {
           var strArr = txtGridSOID.value.split(",");
           txtGridSOID.value = strArr[0];
        }
    
        txtGridSOID1.value = txtGridSOID.value;
    }
    
    if(SelIndex==2)
    {
    
      // -- New Part Number Related Ctrl -- //            
        var Itemcode = new Array();
        var strtxt=txtPartNumber.value;
        Itemcode = strtxt.split(",");
        if (Itemcode.length > 1) {
            txtPartNumber.value = Itemcode[0];
            txtItemID.value = txtPartNumberID.value;
            var strParam = "";
            if (Itemcode[2] == txtPartNumberID.value) {
                if (trimAll(txtGridSOID.value) != "0" && trimAll(txtGridSOID.value) != "") {
                    strParam = fnconcat("ItemID", OleDbTypeInteger, txtPartNumberID.value, 1);
                    strParam += fnconcat("SaleOrderID", OleDbTypeInteger, txtGridSOID.value, 0);
                    fnCallWS("WorkOrderService", strParam, "GetSOItemData", fnGetSOItemData)
                }
                else {
                    strParam = fnconcat("ItemID", OleDbTypeInteger, txtPartNumberID.value, 0);
                    fnCallWS("WorkOrderService", strParam, "GetItemData", fnGetItemData)
                }

            }
            else {
                pnlPartNumber.style.display = "table-cell";
                lblItems.innerText = "Selected Part No '" + Itemcode[0] + "' is now available as New Part No '" + Itemcode[3] + "' \nIf you want to switch to New Part No'" + Itemcode[3] + "' \nPress OK"

                hidNewItemID.value = Itemcode[2];
                hidNewPartNumber.value = Itemcode[3];
                hidOLDItemID.value = txtPartNumberID.value;
                hidOLDPartNumber.value = Itemcode[0];
                if (hidStockFlag.value == "1") {
                    btnCancel.style.display = "none";
                    btnOk.style.display = "none";
                    strParam = txtPartNumberID.value + ',' + Itemcode[2];
                    SearchList.fn_GetItemStock(strParam, fnReturnItemStock);
                }
            }
        }
        // -- New Part Number Related Ctrl -- //  
        
        
        
    }
    
      if(SelIndex==3)
    {
   
      // -- New Part Number Related Ctrl -- //            
        var Itemcode = new Array();
        var strtxt=txtItem.value;
        Itemcode = strtxt.split(",");
        if (Itemcode.length > 1) {
            txtItem.value = Itemcode[0];
            txtPartNumber.value = Itemcode[1];
            txtPartNumberID.value = txtItem_ID.value;
            txtItemID.value = txtItem_ID.value;
            var strParam = "";
            //        if (Itemcode[2] == txtPartNumberID.value) 
            //        {
            if (trimAll(txtGridSOID.value) != "0" && trimAll(txtGridSOID.value) != "") {
                strParam = fnconcat("ItemID", OleDbTypeInteger, txtPartNumberID.value, 1);
                strParam += fnconcat("SaleOrderID", OleDbTypeInteger, txtGridSOID.value, 0);
                fnCallWS("WorkOrderService", strParam, "GetSOItemData", fnGetSOItemData)
            }
            else {
                strParam = fnconcat("ItemID", OleDbTypeInteger, txtPartNumberID.value, 0);
                fnCallWS("WorkOrderService", strParam, "GetItemData", fnGetItemData)
            }
        }
                     
//        }
//        else 
//        {
//            pnlPartNumber.style.display = "table-cell";
//            lblItems.innerText = "Selected Part No '" + Itemcode[0] + "' is now available as New Part No '" + Itemcode[3] + "' \nIf you want to switch to New Part No'" + Itemcode[3] + "' \nPress OK"

//            hidNewItemID.value = Itemcode[2];
//            hidNewPartNumber.value = Itemcode[3];
//            hidOLDItemID.value = txtPartNumberID.value;
//            hidOLDPartNumber.value = Itemcode[0];
//            if(hidStockFlag.value=="1")
//            {
//            btnCancel.style.display = "none";
//            btnOk.style.display = "none";
//            strParam = txtPartNumberID.value + ',' + Itemcode[2];
//            SearchList.fn_GetItemStock(strParam, fnReturnItemStock);
//            }
//        }
        // -- New Part Number Related Ctrl -- //  
        
        
        
    }

     if(SelIndex==4)
      {
            var UOMScale= new Array();
            var strtxt=txtUOM.value;
            UOMScale = strtxt.split(",");
            if(UOMScale.length>1)
            {
                txtUOM.value = UOMScale[0]; 
                txtUOMScale.value = UOMScale[1];
                txtQty.value=custRound(txtQty.value,txtUOMScale.value);
            }
            
            if(trimAll(txtUOMID.value)=="" || trimAll(txtUOMID.value)=="0")
                alert("Enter Valid UOM");
//            else
//            {
//                fnUomConversion(txtBaseUOMID.value, txtUOMID.value, txtQty.value, 0, txtSPGravity.value, txtBaseUOM.value, txtUOM.value, txtItemID.value, 0, 0, 2, 1, fnComConUOMDataResult);
//            }
      }
}

function fnvalidateUOM()
{
    var strerrmsg="";
    fnElements();
    fnGridElements();
    
    if(trimAll(txtPartNumberID.value)=="") 
        strerrmsg+="Part Number\n";
    
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
    {
        txt_Param=document.getElementById(PageGridCtrl+"txtUOM_webfnparam");
        txt_Param.value=",'" + txtPartNumberID.value + "'"
        return true;
    }
}

function fnGetItemData(strResult)
{
    fnGridElements();
    fnElements();

    var strArr = strResult.split("^");

    txtItem.value = strArr[0];
    txtBaseItemID.value = strArr[2];
    txtUOM.value = strArr[3];
    txtUOMID.value = strArr[4];
    txtUOMID1.value = strArr[4];
    txtBaseUOM.value = strArr[3];
    txtBaseUOMID.value = strArr[4];
    txtUOMScale.value = strArr[5];
    txtSPGravity.value = strArr[6];
    if(strArr[7] != "0")
      txtQty.value = strArr[7];
    txtPackingValue.value = strArr[8];

    if (cboAgainst.value == 1)
        txtUOM.disabled = false;
    else
        txtUOM.disabled = true;
        
}

function fnGetSOItemData(strResult)
{
    fnGridElements();
    fnElements();

    var strArr = strResult.split("^");

    txtItem.value = strArr[0];
    txtBaseItemID.value =strArr[2];
    txtUOM.value = strArr[3];
    txtUOMID.value = strArr[4];
    txtUOMID1.value = strArr[4];
    txtBaseUOM.value = strArr[3];
    txtBaseUOMID.value = strArr[4];
    txtUOMScale.value = strArr[5];
    txtSPGravity.value = strArr[6];
    if(strArr[7] != "0")
      txtQty.value = strArr[7];

    txtSODetailId.value  = strArr[9];
    txtBaseUOM.value = strArr[10];
    txtBaseUOMID.value  = strArr[11];
    txtTransQty.value  = strArr[12];
    txtGridCustomerID.value  = strArr[8];
    txtPackingValue.value = strArr[13];
    
    if (cboAgainst.value == 1)
        txtUOM.disabled = false;
    else
        txtUOM.disabled = true;
}

function fnGridValidate()
{
    fnGridElements();
    fnElements();
    fnGridBtnCtrl(false, pageCtrlStr);
    var strerrmsg="";
    
      
    if(trimAll(txtGridSONO.value)=="" || trimAll(txtGridSOID.value)=="")
    {
        txtGridSONO.value = "0";
        txtGridSOID.value = "0";
        txtGridSOID1.value = "0";
    }    
    
    if(trimAll(txtPartNumber.value)=="")
        strerrmsg+="Part Number\n";

    if(trimAll(txtUOMID.value)=="" || trimAll(txtUOMID.value)== "0")
        strerrmsg += "UOM\n";
        
//    else    
//    if(trimAll(txtBaseUOMID.value) != trimAll(txtUOMID.value))
//        if(trimAll(txtSPGravity.value)=="0" || trimAll(txtSPGravity.value)=="")
//            strerrmsg+="This Item does not have Specify Gravity. Enter Specify Gravity in Item Master \n";
 
    if(trimAll(txtQty.value)=="")
        strerrmsg+="Quantity\n";
 
    if(hidOptWODelDate.value !="COMMON")
    {
        if(trimAll(txtGridDeliveryDate.value)=="") 
            strerrmsg+="Delivery Date\n";
            
        if(trimAll(txtGridDeliveryDate.value)!="") 
        {
            var retval = validateDateddMMMyyyy(trimAll(txtGridDeliveryDate.value));
            if(retval==false) 
            strerrmsg+="Delivery Date format DD-MMM-YYYY(01-Jan-2008)\n";
            else
            {
                if(trimAll(txtGridDeliveryDate.value)!="" && trimAll(txtDate.value)!="" ) 
                    if(fnCompareDt(txtDate.value,txtGridDeliveryDate.value)==1)
                        strerrmsg+="Work Order Delivery date should be Greater than or Equal to Work Order Date\n";
            }
        }
    }
    
    if (toNumber(txtUOMID.value)>0)
    {
        if (txtBaseUOMID.value != txtUOMID.value)
        {
            if((trimAll(txtBaseUOMID.value)==1 || trimAll(txtBaseUOMID.value)==2) && (trimAll(txtUOMID.value)==1 || trimAll(txtUOMID.value)==2))
            {
                //Do Nothing
            }
            else
            {
                strerrmsg += "Conversion Formula between  '"+ txtBaseUOM.value + "'  and  '" + txtUOM.value + "' is not defined." ;
            } 
        }
    }

    if(trimAll(txtPackingValue.value)=="0" || trimAll(txtPackingValue.value)=="")
    if(toNumber(txtItemID.value)>=0 && toNumber(txtBaseItemID.value)>0 && toNumber(txtItemID.value) != toNumber(txtBaseItemID.value))
        strerrmsg+="Packing Value is not available for this Item\n";

//Commented By KUMARESAN On 04-Sep-2010

//    if(trimAll(txtBaseItemID.value)=="0" || trimAll(txtBaseItemID.value)=="")
//        strerrmsg+="This Item does not belong to any Loose Item\n";

//Commented By KUMARESAN  On 04-Sep-2010


    if(strerrmsg!="")
    {
        alert("Enter Valid Data for \n" + strerrmsg);
        fnGridBtnCtrl(true, pageCtrlStr);
        return false;
    }
    
    return true;
}

function fnChange(flag)
{
     fnGridElements();
     
     if(flag =="2")
     {   
        txtTransQty.value = txtQty.value;
     }
     
    if(flag==2)
    {
     
        //****************************************************************************
            //If the Quantity is Changed
        //****************************************************************************
        var strerrmsg="";
        
        if(trimAll(txtQty.value)=="")
            txtQty.value="0";
        if(trimAll(txtQty.value)=="0")
            strerrmsg+="Qty Should be Greater than 0 \n";
            
        if(strerrmsg!="")
        {
            fnreplacezero(txtQty);
            return false;
        }
        
        if(strerrmsg=="")
        {
            txtQty.value=custRound(txtQty.value,txtUOMScale.value);
            fnreplacezero(txtQty);
        
            if(trimAll(txtUOMID.value)=="" || trimAll(txtUOMID.value)=="0")
                alert("Enter Valid UOM");
            else
            {                    
//                fnUomConversion(txtBaseUOMID.value, txtUOMID.value, txtQty.value, 0, txtSPGravity.value, txtBaseUOM.value, txtUOM.value, txtItemID.value, 0, 0, 2, 1, fnComConUOMDataResult);
                return true;
            }
        }
    }
}


    function fnclearCtrl()
    {

      

    }
     
   function fnComConUOMDataResult(result)
   {
       fnGridElements();
       var stritemdet = result;
       var stritems = stritemdet.split("^");
       if(result!="")
       {
            if (stritems.length !=0)
            {
                if(trimAll(txtUOMID.value)!="")
                {
                    txtUOMID1.value=txtUOMID.value;
                    txtTransQty.value = custRound(stritems[0], txtUOMScale.value);
                }
               else
                {
                    alert("Select Uom");
                    txtUOM.value="";
                }
                
                fnreplacezero(txtQty);
                fnreplacezero(txtTransQty);
           }
       }
    }
    
function toNumber(str)
{
  if (Number(str))
   return parseFloat(str)
  else
   return 0;
}


function fnOpenPopUp(flag)

       {
            fnElements();
            fnGridElements();
            
            var strerrmsg="";

            if(fnRestrictSplChars()==false)
            return false;
            
              if(cboProperty.value=="-1")
                strerrmsg+="Property Group \n"; 
            
              if(strerrmsg=="")
              
               {
                 if(flag==1)
                    {
                      if(trimAll(txtPartNumberID.value)=="")
                        {
                        window.open("../Manufacture/GN_WorkOrderPopup.aspx?PropertyID="+cboProperty.options[cboProperty.selectedIndex].text + "&strDate="+txtDate.value +"&strCustomer="+"");
                        }
                    
                    else
                        {
                        window.open("../Masters/Item.aspx?id="+txtPartNumberID.value+"&PopID="+1);
                        return true;
                        }
                    }
                }
               else
               {
               alert("Enter Valid Data for.\n" +strerrmsg);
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
                fnGridElements();
                fnElements();
                if (flagIndex == 0) 
                {
                        if(trimAll(txtGridSOID.value)!="0" && trimAll(txtGridSOID.value)!="")
                        {
                            strParam = fnconcat("ItemID", OleDbTypeInteger, hidOLDItemID.value, 1);
                            strParam +=fnconcat("SaleOrderID", OleDbTypeInteger, txtGridSOID.value, 0);        
                            fnCallWS("WorkOrderService",strParam,"GetSOItemData", fnGetSOItemData)
                        }
                        else
                        {
                            strParam = fnconcat("ItemID", OleDbTypeInteger, hidOLDItemID.value, 0);
                            fnCallWS("WorkOrderService",strParam,"GetItemData", fnGetItemData)
                        }
                }
                else if (flagIndex == 1)
                 {
                    txtPartNumberID.value = hidNewItemID.value;
                    txtPartNumber.value = hidNewPartNumber.value;
                    txtItemID.value = hidNewItemID.value;
                    fnCallWS("SearchList", hidNewItemID.value, "fnGetPartno", fndirectresultNew)
//                    if(trimAll(txtGridSOID.value)!="0" && trimAll(txtGridSOID.value)!="")
//                    {
//                     strParam = fnconcat("ItemID", OleDbTypeInteger, hidNewItemID.value, 1);
//                     strParam +=fnconcat("SaleOrderID", OleDbTypeInteger, txtGridSOID.value, 0);        
//                     fnCallWS("WorkOrderService",strParam,"GetSOItemData", fnGetSOItemData)
//                    }
//                    else
//                    {
//                     strParam = fnconcat("ItemID", OleDbTypeInteger, hidNewItemID.value, 0);
//                     fnCallWS("WorkOrderService",strParam,"GetItemData", fnGetItemData)
//                    }
                }
                pnlPartNumber.style.display = "none";
                hidNewItemID.value = "";
                hidNewPartNumber.value = "";
                hidOLDItemID.value = "";
                hidOLDPartNumber.value = "";
            }
            // -- New Part Number Related Ctrl -- //

            function fndirectresultNew(result) {

                fnGridElements();
                lblItemStock.innerText = "";
                var stritemdet = result;
                var stritems = stritemdet.split("^");
                if (stritems.length != 0) {
                    txtPartNumber.value = stritems[1];
                    txtPartNumberID.value = stritems[0];
                    fnSelectItem(2);
                }
            }
