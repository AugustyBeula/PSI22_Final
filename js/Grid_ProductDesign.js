// JScript File

var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
var ctrlBasestr=masterctrl +"_" + contentholder+"_" ;
var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     
var GridStagectrlstr=masterctrl +"_" + contentholder+"_" + "FIFTHLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
var ctrlStagegrid=masterctrl +"_" + contentholder+"_" + "FIFTHLEVEL"+ "_"+"SECONDLEVEL"+"_";


var txtPartnumber;
var txtitem;
var txt_ItemID;
var txtQty;
var lblMsg;
var txtUOMScale;     
var txt_TransUOM;
var txt_TransUOMID;
var txt_BaseUomID;
var txt_BaseUomName;
var txtPartnumberid;
var txt_SPGravity;
var txt_TransQty;
var txt_TransUID;
var txt_ItemStage;
var txt_ItemStage_Id;
var txt_ItemStageId;

var gv_Stage;
var txt_Stage;
var txt_Stage_Id;
var txt_StageId;
var dd_ProductionType;
var dd_ProductionTypeId;
var txt_ProductionPoint;
var txt_ProductionPoint_Id;
var txt_ProductionPointId;
var txt_Expenses;
var txt_Consumable_Cost;
var txt_DesignStageID;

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
    
    txtPartnumber=document.getElementById(Gridctrlstr+"txt_PartNumber_txtsearch");
    txtPartnumberid=document.getElementById(Gridctrlstr+"txt_PartNumber_id");
    txtitem=document.getElementById(Gridctrlstr+"txt_Item");
    txt_ItemID=document.getElementById(Gridctrlstr+"txt_ItemID");
    txtQty=document.getElementById(Gridctrlstr+"txt_Qty");
    txt_BaseUomID=document.getElementById(Gridctrlstr+"txt_BaseUomID");
    
    txt_TransUOM=document.getElementById(Gridctrlstr+"txt_TransUOM_txtsearch");
    txt_TransUOMID=document.getElementById(Gridctrlstr+"txt_TransUOM_id");
    txt_BaseUomName=document.getElementById(Gridctrlstr+"txt_BaseUomName");
    txt_SPGravity=document.getElementById(Gridctrlstr+"txt_SPGravity");
    txt_TransQty=document.getElementById(Gridctrlstr+"txt_TransQty");
    txt_TransUID=document.getElementById(Gridctrlstr+"txt_TransUomID");
    txtUOMScale=document.getElementById(Gridctrlstr+"txt_UOMScale");
    txt_ItemStage=document.getElementById(Gridctrlstr+"txt_ItemStage_txtsearch");
    txt_ItemStage_Id=document.getElementById(Gridctrlstr+"txt_ItemStage_id");
    txt_ItemStageId=document.getElementById(Gridctrlstr+"txt_ItemStageId");
 
    gv_Stage=document.getElementById(ctrlStagegrid+"GV_IdeaGrid");   
    txt_Stage=document.getElementById(GridStagectrlstr+"txt_Stage_txtsearch");
    txt_Stage_Id=document.getElementById(GridStagectrlstr+"txt_Stage_id");
    txt_StageId=document.getElementById(GridStagectrlstr+"txt_StageId");
    dd_ProductionType=document.getElementById(GridStagectrlstr+"dd_ProductionType");
    dd_ProductionTypeId=document.getElementById(GridStagectrlstr+"dd_ProductionTypeId");
    txt_ProductionPoint=document.getElementById(GridStagectrlstr+"txt_ProductionPoint_txtsearch");
    txt_ProductionPoint_Id=document.getElementById(GridStagectrlstr+"txt_ProductionPoint_id");
    txt_ProductionPointId=document.getElementById(GridStagectrlstr+"txt_ProductionPointId");
    txt_Expenses=document.getElementById(GridStagectrlstr+"txt_Expenses");
    txt_Consumable_Cost=document.getElementById(GridStagectrlstr+"txt_Consumable Cost");
    txt_DesignStageID=document.getElementById(GridStagectrlstr+"txt_DesignStageID");
    
    // -- New Part Number Related Ctrl -- //    
    pnlPartNumber = document.getElementById(pageCtrlStr + "pnlPartNewNumber");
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
}


//function fnStageGridValidate()
//{

//}
function fnGridValidate()
{
    
    var strerrmsg="";
    fnGridElements();
    fnElements();
    fnGridBtnCtrl(false, ctrlstrgrid);
    
    if(trimAll(txt_ItemStage_Id.value)=="")
        strerrmsg+="Stage\n";
        
    if(trimAll(txtPartnumber.value)=="") 
        strerrmsg+="Part Number\n";

    if(trimAll(txtPartnumber.value)!="")    
        if(trimAll(txtPartnumberid.value)=="")
            strerrmsg+="Part Number\n";   

    if(trimAll(txtitem.value)=="")
        strerrmsg+="Item\n";
        
    if(trimAll(txt_ItemID.value)!="")    
        if(trimAll(txtPartnumberid.value)==trimAll(txtItemID.value))
            strerrmsg+="Choose different Part Number in Raw Material Grid\n";
        
//    if(trimAll(txt_TransUOMID.value)=="") 
//        strerrmsg+="UOM\n";

    if(trimAll(txtQty.value)=="") 
        txtQty.value="0";

    if(parseFloat(txtQty.value)==0) 
        //strerrmsg+="Used% must be greater than zero\n"; 
         strerrmsg+="Qty must be greater than zero\n";
    
     if(gv_Stage.rows.length<=1 || gv_Stage==null )
        strerrmsg+="Stage Details \n";
            
    if(hidBaseItemUOMID.value == "1" || hidBaseItemUOMID.value == "2")
    {
        if(trimAll(txt_SPGravity.value)=="" || trimAll(txt_SPGravity.value)=="0")
            strerrmsg+="This Item does not have Specify Gravity.\n Enter Specify Gravity in Item Master \n";  
            
        if((trimAll(txt_BaseUomID.value)!="1" && trimAll(txt_BaseUomID.value)!="2") || (cboUOM.value !="1" && cboUOM.value !="2"))
            strerrmsg+="Conversion Formula between  '"+ txt_BaseUomName.value + "'  and  '" + cboUOM.options[cboUOM.selectedIndex].text + "'  is not defined.Call IDEATEC for Assistance."
    }

    fnreplacezero(txtQty);
    

    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        fnGridBtnCtrl(true, ctrlstrgrid);
        return false;
    }
    else
        fnTruncateDecimal(txtQty);
       
    //txtQty.value=custRound(txtQty.value,hidBaseItemUOMScale.value);
    txtQty.value=custRound(txtQty.value,txtUOMScale.value);
        
    return true;
}

function fnStageGridValidate()
{
    var strerrmsg="";    
    fnGridElements();
    fnElements();
    fnGridBtnCtrl(false, ctrlStagegrid);
    
    if(trimAll(txt_Stage_Id.value)=="")
        strerrmsg+="Stage\n";
        
    if(dd_ProductionType.value=="-1")
       strerrmsg+="Production Type";
       
     if(txt_ProductionPoint_Id.value=="")
       strerrmsg+="Unit/Contractor";   

    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        fnGridBtnCtrl(true, ctrlStagegrid);
        return false;
    }
    else
        return true;
}


function fnChange(flag)
{
    var strerrmsg="";
    fnGridElements();
    fnElements();

         if(flag==1)
            {
                if(dd_ProductionType.value=="-1")
                    strerrmsg+="Production Type";
                    
                if(dd_ProductionType.value!="-1")
                    dd_ProductionTypeId.value=dd_ProductionType.value;
                    
                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    txt_ProductionPoint.value="";
                    txt_ProductionPoint_Id.value="";
                    txt_ProductionPointId.value="";
                    return false;
                }
                if(strerrmsg=="")
                {
                    txt_ProductionPoint.value="";
                    txt_ProductionPoint_Id.value="";
                    txt_ProductionPointId.value="";
//                    fnclearCtrl();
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
        {
            txtQty.value=custRound(txtQty.value,txtUOMScale.value);
            //txtQty.value=custRound(txtQty.value,hidBaseItemUOMScale.value);
         }


        if(fnIsValidNumber(txtQty.value)==false)
        {
            txtQty.value="";
        }   

        if(strerrmsg!="")
        {
            alert("Enter Valid Data for.\n" +strerrmsg);
            fnreplacezero(txtQty);
            return false;
        }
        if(trimAll(strerrmsg)=="")
        {
        
//            if(parseFloat(txtQty.value)>0)
//            {
//                strParam =fnconcat("itemID" , OleDbTypeInteger  ,txt_ItemID.value,1);
//                strParam +=fnconcat("Qty" , OleDbTypeNumeric  ,txtQty.value,1);
//                strParam +=fnconcat("StockPointID" , OleDbTypeInteger  ,cbo_StockPoint.value,1);
//                strParam +=fnconcat("VoucherID" , OleDbTypeBigInt  ,hid_id.value,0);
//                fnCallWS("ProductDesignService",strParam,"GetCostPrice",directresultCostPrice)
//            }
            
            if(trimAll(txt_SPGravity.value)=="0")
            {
                alert("This Item does not have Specify Gravity.\n Enter Specify Gravity in Item Master \n");
                return false;
            }
            else
            {
//                fnUomConversion(txt_BaseUomID.value, txt_TransUOMID.value,txtQty.value,0,txt_SPGravity.value,txt_BaseUomName.value, txt_TransUOM.value,0,0,0,1,0,fnConvUOMDataresult);
            }

            return true;
        }
    }

}



function fnSelectItem(selindex)
{
    
    
    fnElements();
    fnGridElements();

    if(selindex==1)
    {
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
            if (Itemcode[2] == txtPartnumberid.value) {
                var strParam = "";
                strParam = fnconcat("itemcode", OleDbTypeVarChar, Itemcode[0], 1);
                strParam += fnconcat("Date", OleDbTypeDBDate, txtDate.value, 1);
                fnCallWS("ProductDesignService", strParam, "fn_GetItemData", "fn_RetItemDet");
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
                    btnCancel1.style.display = "none";
                    btnOk1.style.display = "none";
                    strParam = txtPartnumberid.value + ',' + Itemcode[2];
                    SearchList.fn_GetItemStock(strParam, fnReturnItemStock);
                }
                else {
                    btnCancel1.style.display = "none";
                    btnOk1.style.display = "none";
                    btnCancel.style.display = "table-cell";
                    btnOk.style.display = "table-cell";
                }
            }
        }
        // -- New Part Number Related Ctrl -- //    
            
            
        }
    }
    
    if(selindex==2)
    {
        var UOMScale= new Array();
        var strtxt=txt_TransUOM.value;
        UOMScale = strtxt.split(",");
        if(UOMScale.length>1)
        {
            txt_TransUOM.value = UOMScale[0]; 
            txtUOMScale.value = UOMScale[1];
            //txtQty.value=custRound(txtQty.value,hidBaseItemUOMScale.value);
            txtQty.value=custRound(txtQty.value,txtUOMScale.value);
        }

        if(trimAll(txt_SPGravity.value)=="0")
        {
            alert("This Item does not have Specify Gravity.\n Enter Specify Gravity in Item Master \n");
            return false;
        }
        else
        {
            //fnUomConversion(txt_TransUOMID.value,txt_BaseUomID.value,txtQty.value,txt_TransRate.value,txt_SPGravity.value,txt_TransUOM.value,txt_BaseUomName.value);
        }
    }
    if(selindex==3)
    {
      if(trimAll(txt_ItemStage_Id.value)=="")
        {  
            alert("Select Stage");
            return false;
        }
        else
        {
           txt_ItemStageId.value=txt_ItemStage_Id.value;  
           return true;           
        }

    }
}

function fn_RetItemDet(result)
{
    
    fnElements();
    fnGridElements();
    
    var stritemdet = result;
    var stritems = stritemdet.split("^");
    if (stritems.length !=0)
    {
        txtitem.value = stritems[0];
        txt_ItemID.value = stritems[1];
        txtQty.value = stritems[2];
        
        if(hidBaseItemUOMID.value == "1" || hidBaseItemUOMID.value == "2")
        {
            txt_TransUOM.value = cboUOM.options[cboUOM.selectedIndex].text;
            txt_TransUOMID.value = cboUOM.value;
        }
        else
        {
            txt_TransUOM.value = stritems[4];
            txt_TransUOMID.value = stritems[5];
        }
            
        txt_BaseUomName.value=stritems[4];
        txt_TransUID.value = txt_TransUOMID.value;
        txt_BaseUomID.value = stritems[5];
        txtUOMScale.value = stritems[6];
        txt_SPGravity.value=stritems[7];
        txt_TransQty.value=stritems[2];
        
        txt_TransUOM.disabled=true;
        

        //txtQty.value=custRound(txtQty.value,hidBaseItemUOMScale.value);
        txtQty.value=custRound(txtQty.value,txtUOMScale.value);
        fnreplacezero(txtQty);
    }
}

function fnConvUOMDataresult(result)
{
    fnGridElements();
    var stritemdet = result;
    var stritems = stritemdet.split("^");
   
    if(result!="")
    {
        if (stritems.length !=0)
        {
            txt_TransQty.value = stritems[0];
            fnreplacezero(txt_TransQty);
       }   
    }
    else
    {
        txt_TransUOM.value="";
        txt_TransUOMID.value="";
        txt_TransQty.value="";
        txt_TransUID.value="";
    }
    
}


function fnvalidateUOM()
{
    var strerrmsg="";
    fnElements();
    fnGridElements();
    
    if(trimAll(txtPartnumberid.value)=="") 
        strerrmsg+="Part Number\n";
    
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
    {
        txt_Param=document.getElementById(Gridctrlstr+"txt_TransUOM_webfnparam");
        txt_Param.value=",'" + txtPartnumberid.value + "'"
        return true;
    }
}



function fnvalidateProductionType()
{
    var strerrmsg="";
    fnElements();
    fnGridElements();
    
    if(trimAll(dd_ProductionTypeId.value)=="-1") 
        strerrmsg+="Production Type\n";
    
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
    {
        txt_Param=document.getElementById(GridStagectrlstr+"txt_ProductionPoint_webfnparam");
        txt_Param.value=",'" + dd_ProductionTypeId.value + "'"
        return true;
    }
}

function fnStageSectected()
{
  var strerrmsg="";
  fnElements();
  fnGridElements();  
  txt_StageId.value=txt_Stage_Id.value;  
//  if(hidStageID.value=="")
//    hidStageID.value=txt_Stage_Id.value;
//  else
//    hidStageID.value+=","+txt_Stage_Id.value;  
    
 return true;
}

function fnProductionTypeSelect()
{
  var strerrmsg="";
  fnElements();
  fnGridElements();  
  txt_ProductionPointId.value=txt_ProductionPoint_Id.value;  
  txt_Expenses.value="0";
  return true;
}

    
function fnValItemStage()
{
    
  var strerrmsg="";
  fnElements();
  fnGridElements();    
 
  if(trimAll(txtItemID.value)=="")
    {
        strerrmsg+="Base PartNumber \n";
        txtPartNumber.focus();
    }
  
  if(gv_Stage==null)
    {
       strerrmsg+="Stage\n";
       txt_Stage.focus();     
    } 
    
   if(gv_Stage!=null)
    {
     if(gv_Stage.rows.length==0)
     {
       strerrmsg+="Stage\n";
       txt_Stage.focus();
     }
    } 
     
   if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
     {   
       txt_Param=document.getElementById(Gridctrlstr+"txt_ItemStage_webfnparam");
       txt_Param.value = ",'" + hidSessionId.value + "'"
       return true;
     }   
}


function fnValidateStage()
{
 var strerrmsg="";
  fnElements();
  fnGridElements();    
 
  if(trimAll(txtItemID.value)=="")
    {
        strerrmsg+="Base PartNumber \n";
        txtPartNumber.focus();
    }
           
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

function fnStageCtrlCler()
 {
   fnElements();
   fnGridElements();    
   txt_Stage.value="";
    txt_Stage_Id.value="";
    txt_StageId.value="";
//    dd_ProductionType.value="";
//    dd_ProductionTypeId.value="0";
    txt_ProductionPoint.value="";
    txt_ProductionPoint_Id.value="";
    txt_ProductionPointId.value="";
    txt_Expenses.value="";
    txt_DesignStageID.value="0";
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
            strParam =fnconcat("itemcode" , OleDbTypeVarChar  ,hidOLDPartNumber.value,1);
            strParam += fnconcat("Date", OleDbTypeDBDate, txtDate.value, 1);
            fnCallWS("ProductDesignService", strParam, "fn_GetItemData", "fn_RetItemDet");
    }
    else if (flagIndex == 1) 
    {
        txtPartnumberid.value = hidNewItemID.value;
        txtPartnumber.value = hidNewPartNumber.value;
        fnCallWS("SearchList", hidNewItemID.value, "fnGetPartno", fndirectresultNew)
//        strParam =fnconcat("itemcode" , OleDbTypeVarChar  ,hidNewPartNumber.value,1);
//        strParam +=fnconcat("Date" , OleDbTypeDBDate,txtDate.value,1);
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
        txtPartnumber.value = stritems[1];
        txtPartnumberid.value = stritems[0];
        fnSelectItem(1);
    }
}


function fnStagechange(flag) {
    var strerrmsg = "";
    fnGridElements();
    fnElements();
    if (flag == 1) {
        if (trimAll(txt_Expenses.value) != "")
            txt_Expenses.value = custRound(txt_Expenses.value, RatePrecision);
            
    }
    if (flag == 2) {
        if (trimAll(txt_Consumable_Cost.value) != "")
            txt_Consumable_Cost.value = custRound(txt_Consumable_Cost.value, RatePrecision);
            
    }
}