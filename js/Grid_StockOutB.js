// JScript File

  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_" ;
  var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
  var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     
  var txtPartnumber;
  var txtitem;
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
  var txt_SerialNoName;
  var txt_SerialNoType;
  
  var txt_RQNo;
  var txt_RQNoid;
  var txt_RQID;
  var ddRQItem;
  var ddRQItemid;
  var RQDetailid;
  var hidAdhocStkOutBranch;

function fnGetGridElements()
{
    txt_RQNo=document.getElementById(Gridctrlstr+"txt_RQNo_txtsearch");
    txt_RQNoid=document.getElementById(Gridctrlstr+"txt_RQNo_id");
    txt_RQID=document.getElementById(Gridctrlstr+"txt_RQID");
    ddRQItem=document.getElementById(Gridctrlstr+"dd_RQItem_RQDetailId_txtsearch");
    ddRQItemid=document.getElementById(Gridctrlstr+"dd_RQItem_RQDetailId_id");
    RQDetailid=document.getElementById(Gridctrlstr+"txt_RQDetailId");
 
    txtPartnumber=document.getElementById(Gridctrlstr+"txt_Partnumber_txtsearch");
    txtPartnumberid=document.getElementById(Gridctrlstr+"txt_PartNumber_id");
    txtitem=document.getElementById(Gridctrlstr+"txt_Item");
    txtItemId=document.getElementById(Gridctrlstr+"txt_ItemId");
    txtQty=document.getElementById(Gridctrlstr+"txt_Qty");
    txtRate=document.getElementById(Gridctrlstr+"txt_Rate");
    txtuom=document.getElementById(Gridctrlstr+"txt_uom");
    txtuomid=document.getElementById(Gridctrlstr+"txt_uomid");
    
    txtUOMScale=document.getElementById(Gridctrlstr+"txt_UOMScale");
    txtAmount=document.getElementById(Gridctrlstr+"txt_Amount");
    btnitem=document.getElementById(Gridctrlstr+"btn_item");
    txt_ChangeIndex=document.getElementById(ctrlSecondstr+"txtChangeIndex");
    txt_SaleRate=document.getElementById(Gridctrlstr+"txt_SalRate");
    txt_SerialNoName=document.getElementById(Gridctrlstr+"txt_SerialNoName");
    txt_SerialNoType=document.getElementById(Gridctrlstr+"txt_SerialNoType");
    hidAdhocStkOutBranch=document.getElementById(ctrlBasestr+"hidAdhocStkOutBranch"); 
    
         
       
}
          
 
function fnGridValidate()
{

    var strerrmsg="";
    fnElements();
    fnGetGridElements();
    fnGridBtnCtrl(false, ctrlstrgrid);

    if (cbo_Against.value == "2")
    {
        if(trimAll(txt_RQNoid.value)=="") 
            strerrmsg+="StockRequest NO\n";

        if(trimAll(ddRQItemid.value)=="")
            strerrmsg+="Part Number\n";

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
        strerrmsg+="Item\n";
                           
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


    if(strerrmsg!="")
    {
        fnreplacezero(txtRate);
        fnreplacezero(txtAmount);
        alert("Enter Valid Data for.\n" +strerrmsg);
        fnGridBtnCtrl(true, ctrlstrgrid);
        return false;
    }
    else
    {
        //fnTruncateDecimal(txtRate);
        fnTruncateDecimal(txtQty);
        txtQty.value=custRound(txtQty.value,txtUOMScale.value);
        //txtRate.value=custRound(txtRate.value,RatePrecision);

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
            var Itemcode = new Array();
            var strtxt=txtPartnumber.value;
            Itemcode = strtxt.split(",");
            txtPartnumber.value = Itemcode[0];    

            var strParam="";
            strParam =fnconcat("itemcode" , OleDbTypeVarChar  ,Itemcode[0],1);
            strParam +=fnconcat("Date" , OleDbTypeDBDate,txt_Date.value,1);
            fnCallWS("StockSOBService",strParam,"fn_GetItemData","fn_RetItemDet") 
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
        if(ddRQItem.value=="-1")
        {  
            alert("Select an Item");
            txtItem.value="";
            txtRate.value="";
            txtQty.value="";
            txtuom.value="";
            txtAmount.value="";
            return false;
        }
        else
        {
            fnGetGridElements();
            var Itemcode = new Array();
            var strtxt=ddRQItem.value;
            Itemcode = strtxt.split(",");
            ddRQItem.value=Itemcode[0];
            strParam =fnconcat("StockRequestDetailID" , OleDbTypeInteger  ,ddRQItemid.value,1);
            strParam +=fnconcat("Date" , OleDbTypeDBDate,txt_Date.value,1);
            strParam +=fnconcat("StockOutBID" , OleDbTypeInteger  ,hid_id.value,1);
            fnCallWS("StockSOBService",strParam,"fn_GetStockRequestpartnoDet","fn_RetStockRequestpartnoDet")
        }         
    }   
   
}


function fn_RetStockRequestpartnoDet(result) {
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
        txt_SerialNoType.value=stritems[8];
        txt_SerialNoName.value=stritems[9];
        
        txt_SaleRate.value=custRound(txt_SaleRate.value,RatePrecision);
        fnreplacezero(txtQty);
        fnreplacezero(txt_SaleRate);
        fnChange(2);
        //fnchange(2);
    }
}

      
function fn_RetItemDet(result) {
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
        txtAmount.value=
        txtQty.value=custRound(txtQty.value,txtUOMScale.value);
        //txtRate.value=custRound(txtRate.value,RatePrecision);
        //txtAmount.value = parseFloat(txtRate.value) * parseFloat(txtQty.value) 
        fnreplacezero(txtQty);
        //fnreplacezero(txtRate);
        fnreplacezero(txtAmount);

    }

}
                
function fnvalidatepartnumber()
{
    fnElements();
    var strerrmsg="";
    if(cbo_StockPoint.value=="-1")
        strerrmsg+="StockPoint \n";
        
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        cbo_StockPoint.focus();
        return false;
    }
    else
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
        cbo_StockPoint.focus();
        return false;
    }
    else
    {
        txt_Param = document.getElementById(Gridctrlstr+"txt_RQNo_webfnparam");
        txt_Param.value="," + hid_id.value + ",'" + txt_Date.value + "'" + "," + cbo_BranchT0.value;
        return true;
    }
}
     
    