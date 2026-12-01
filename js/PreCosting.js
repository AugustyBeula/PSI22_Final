// JScript File

var strService="PreCostingService";
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_";
var ctrlstrgrid=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
var ctrlBasestr=masterctrl +"_" + contentholder+"_";


var cboDesignNo;
var txtDate;
var txtItemID;
var txtPartNumber;
var txtItem;
var txtProcessLossPercent;
var hidqtyoverridable;
var ModeF="";
var hidreateoverride;
var hidDate;
var hidid;

var hidBaseItemUOMID;
var hidBaseItemUOMName;
var hidBaseItemUOMScale;
var txtDirectExpenses;
var txtGrandTotal;
var txtTargetQty;
var txtRawMaterialCost;
////var txtProductCostPerUnit;
//var hidLoadDesignNos;
var hidBaseItemID;
var hidBaseItemCode;

var txtPLPercentValue;
var txtDirectExpensesValue;
var hidIndirectExpenses;
var hidExciseDuty;
var hidEdCess;
var hidHSecCess;
////var txtDesignNo;
var hidDesignID;

////var pnlDesignNos;
var hidDirectExpenses;
var hidDesignDate;
var pnlRawMetrialCost;
var pnlPackingMetrialCost;

var txtDesignUOM;
var hidDesignUOMID;
////var lblDesignUOM;
////var txtProductCostPerBaseUOM;
////var lblBaseUOM;
////var txtDesignSPGravity;
var txtInDirectExpenses;
var hidTransTargetQty;
var btnShowAllDesigns;
var btnAppDate;
var chkIsApproved;
var txtApprovaldate;
var hidNo;
var btnOpenPackingCost;
var btnOpenRawMaterialCost;
var btnGoProductDesign;
var btnPDRefresh;

////var txtProductCostPerBaseUOM;

var txtConsumableCost;
var txtOtherExpenses;
var txtPackingCost;
var txtInDEAmount;
var txtNettCost;
var txtListPrice;
var txtMargin;
var txtMarginValue;    
var hidClose;
var hidRawMaterialOpen;
function fnservice()
{
    return strService;
}

function fnElements()
{
    
    hidqtyoverridable=document.getElementById(pageCtrlStr+"hidqtyoverridable");
    cboDesignNo=document.getElementById(pageCtrlStr+"cboDesignNo");
    txtDate=document.getElementById(pageCtrlStr+"txtDate");
    txtPartNumber=document.getElementById(pageCtrlStr+"usrctrlPartNumber_txtsearch");
    txtItemID=document.getElementById(pageCtrlStr+"usrctrlPartNumber_id");
    txtItem=document.getElementById(pageCtrlStr+"txtItem");
    txtProcessLossPercent=document.getElementById(pageCtrlStr+"txtProcessLossPercent");
    gv_ID=document.getElementById(pageCtrlStr+"gvwPreCosting");
    hidreateoverride=document.getElementById(pageCtrlStr+"hidreateoverride");
    hidDate=document.getElementById(pageCtrlStr+"hidDate");
    hidid=document.getElementById(pageCtrlStr+"hidid");
    hidBaseItemUOMID=document.getElementById(pageCtrlStr+"hidBaseItemUOMID");
    hidBaseItemUOMName=document.getElementById(pageCtrlStr+"hidBaseItemUOMName");
    hidBaseItemUOMScale=document.getElementById(pageCtrlStr+"hidBaseItemUOMScale");
    txtDirectExpenses=document.getElementById(pageCtrlStr+"txtDirectExpenses");
    txtGrandTotal=document.getElementById(pageCtrlStr+"txtGrandTotal");
    txtTargetQty=document.getElementById(pageCtrlStr+"txtTargetQty");
    txtRawMaterialCost=document.getElementById(pageCtrlStr+"txtRawMaterialCost");
    ////    txtProductCostPerUnit=document.getElementById(pageCtrlStr+"txtProductCostPerUnit");
    //hidLoadDesignNos=document.getElementById(pageCtrlStr+"hidLoadDesignNos");
    hidBaseItemID=document.getElementById(pageCtrlStr+"hidBaseItemID");
    hidBaseItemCode=document.getElementById(pageCtrlStr+"hidBaseItemCode");
    
    txtPLPercentValue=document.getElementById(pageCtrlStr+"txtPLPercentValue");
    txtDirectExpensesValue=document.getElementById(pageCtrlStr+"txtDirectExpensesValue");
    hidIndirectExpenses=document.getElementById(pageCtrlStr+"hidIndirectExpenses");
    hidExciseDuty=document.getElementById(pageCtrlStr+"hidExciseDuty");
    hidEdCess=document.getElementById(pageCtrlStr+"hidEdCess");
    hidHSecCess=document.getElementById(pageCtrlStr+"hidHSecCess");

    ////    txtDesignNo=document.getElementById(pageCtrlStr+"txtDesignNo");
    hidDesignID=document.getElementById(pageCtrlStr+"hidDesignID");

    ////    pnlDesignNos=document.getElementById(pageCtrlStr+"pnlDesignNos");
    hidDirectExpenses=document.getElementById(pageCtrlStr+"hidDirectExpenses");
    hidDesignDate=document.getElementById(pageCtrlStr+"hidDesignDate");
    
    pnlRawMetrialCost=document.getElementById(pageCtrlStr+"pnlRawMetrialCost");
    pnlPackingMetrialCost=document.getElementById(pageCtrlStr+"pnlPackingMetrialCost");
    
    txtDesignUOM=document.getElementById(pageCtrlStr+"txtDesignUOM");
    hidDesignUOMID=document.getElementById(pageCtrlStr+"hidDesignUOMID");
    ////    lblDesignUOM=document.getElementById(pageCtrlStr+"lblDesignUOM");

    ////    txtProductCostPerBaseUOM=document.getElementById(pageCtrlStr+"txtProductCostPerBaseUOM");
    ////    lblBaseUOM=document.getElementById(pageCtrlStr+"lblBaseUOM");
    ////    txtDesignSPGravity=document.getElementById(pageCtrlStr+"txtDesignSPGravity");
    txtInDirectExpenses=document.getElementById(pageCtrlStr+"txtInDirectExpenses");
    
    hidTransTargetQty=document.getElementById(pageCtrlStr+"hidTransTargetQty");
    btnShowAllDesigns=document.getElementById(pageCtrlStr+"btnShowAllDesigns");

    ////    txtProductCostPerBaseUOM=document.getElementById(pageCtrlStr+"txtProductCostPerBaseUOM");

    btnAppDate = document.getElementById("btnAppDate");
    chkIsApproved = document.getElementById(pageCtrlStr+"chkIsApproved");
    txtApprovaldate = document.getElementById(pageCtrlStr+"txtApprovaldate");
    hidNo = document.getElementById(pageCtrlStr+"hidNo");
    
    btnOpenPackingCost = document.getElementById(pageCtrlStr+"btnOpenPackingCost");
    btnOpenRawMaterialCost = document.getElementById(pageCtrlStr+"btnOpenRawMaterialCost");
    btnGoProductDesign = document.getElementById(pageCtrlStr+"btnGoProductDesign");
    btnPDRefresh = document.getElementById(pageCtrlStr + "btnPDRefresh");

    txtConsumableCost = document.getElementById(pageCtrlStr + "txtConsumableCost");
    txtOtherExpenses = document.getElementById(pageCtrlStr + "txtOtherExpenses");
    txtPackingCost = document.getElementById(pageCtrlStr + "txtPackingCost");
    txtInDEAmount = document.getElementById(pageCtrlStr + "txtInDEAmount");
    txtNettCost = document.getElementById(pageCtrlStr + "txtNettCost");
    txtListPrice = document.getElementById(pageCtrlStr + "txtListPrice");
    txtMargin = document.getElementById(pageCtrlStr + "txtMargin");
    txtMarginValue = document.getElementById(pageCtrlStr + "txtMarginValue");
    hidClose=document.getElementById(pageCtrlStr + "hidClose");
    hidRawMaterialOpen=document.getElementById(pageCtrlStr + "hidRawMaterialOpen");
    
}

function fnvalidate()
{ 
    var strerrmsg="";
    if(fnRestrictSplChars()==false)
        return false;
          
    fnElements();
    
    if(trimAll(txtItemID.value)=="")
        strerrmsg+="PartNumber \n";

    if(trimAll(cboDesignNo.value)=="-1" || trimAll(cboDesignNo.value)=="")
        strerrmsg+="DesignNo \n";

    if(trimAll(txtDate.value)=="")
        strerrmsg="Date \n";
        
//    if(trimAll(txtDesignQuantity.value)=="")
//        strerrmsg+="Quality Std. ref. \n";
        
        
    if(trimAll(hidDate.value)!="" && trimAll(txtDate.value)!="" ) 
        if(fnCompareDt(txtDate.value,hidDate.value)==1)
            strerrmsg+="Date should be Less than or Equal to Current Date\n";
           
    if(trimAll(txtApprovaldate.value)!="") 
    {
        if(fnCompareDt(txtApprovaldate.value,hidDate.value)==1)
            strerrmsg+="Approved Date should be Less than or Equal to Current Date\n";
        else if(fnCompareDt(txtApprovaldate.value,txtDate.value)==2)
            strerrmsg+="Approved Date should be greater than or Equal to Precosting Date\n";
        
    }
            
            
    if(chkIsApproved.checked==true)
    {
        if(trimAll(txtApprovaldate.value)=="")
            strerrmsg+="Approved Date\n";
    }


    if (trimAll(txtRawMaterialCost.value) == "")
        strerrmsg += "RawMaterial Cost \n";

    if (parseFloat(txtRawMaterialCost.value) <=0)
        strerrmsg += "RawMaterial Cost > 0 \n";
        
    if (trimAll(txtListPrice.value) == "")
        strerrmsg += "List Price \n";

    if (parseFloat(txtListPrice.value) <= 0)
        strerrmsg += "List Price > 0 \n";
       
        
    if (hidRawMaterialOpen.value==1 && hidClose.value != 1)
        strerrmsg +="Close Raw Material Details";
        
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
        return true;
}



function CallWebMethod(methodType)
{
    lblMsg=document.getElementById("lblmsg");
    lblMsg.innerText ="";

    var stractive=true;
    var strinactive=false;

    fnElements();

    var strparam="";

        switch(methodType)
            {
                case "insert":                        
                        ModeFlag=true;
                        ModeF=1;
                        
                        strparam += fnconcat("PreCostingID" , OleDbTypeBigInt  ,"",1);
                        strparam += fnconcat("BranchID" , OleDbTypeInteger  , "pBranchID",1);
                        strparam += fnconcat("Year" , OleDbTypeInteger  , "pYear",1);
                        strparam += fnconcat("No" , OleDbTypeInteger  , "",1);
                        strparam += fnconcat("Date" , OleDbTypeDBDate  , txtDate.value,1);
                        strparam += fnconcat("ItemID" , OleDbTypeInteger  ,txtItemID.value,1);
                        strparam += fnconcat("DesignID" , OleDbTypeBigInt  ,cboDesignNo.value,1);
                        strparam += fnconcat("DesignQuantity" , OleDbTypeNumeric  , hidTransTargetQty.value,1);      
                        strparam += fnconcat("Trans_DesignQuantity" , OleDbTypeNumeric  , txtTargetQty.value,1);
                        strparam += fnconcat("Trans_UOMID" , OleDbTypeInteger  , hidDesignUOMID.value,1);
                        ////strparam += fnconcat("SPGravity" , OleDbTypeNumeric  , txtDesignSPGravity.value,1);
                        strparam += fnconcat("TotalRawMaterialCost" , OleDbTypeNumeric  , txtRawMaterialCost.value,1);
                        strparam += fnconcat("ProcessLossPercent" , OleDbTypeNumeric  , txtProcessLossPercent.value,1);
                        strparam += fnconcat("ProcessLossAmount" , OleDbTypeNumeric  , txtPLPercentValue.value,1);
                        //strparam += fnconcat("DirectExpensesPrecent" , OleDbTypeNumeric  , txtDirectExpenses.value,1);
                        //Umai 10-Dec-2014 Direct Expense amount is enough
                        strparam += fnconcat("DirectExpensesPrecent" , OleDbTypeNumeric  , 0,1);
                        strparam += fnconcat("TotalDirectExpenses", OleDbTypeNumeric, txtDirectExpensesValue.value, 1);
                        
                        strparam += fnconcat("ConsumableCost", OleDbTypeNumeric, txtConsumableCost.value, 1);
                        strparam += fnconcat("OtherExpenses", OleDbTypeNumeric, txtOtherExpenses.value, 1);

                        strparam += fnconcat("GrandTotal", OleDbTypeNumeric, txtGrandTotal.value, 1);
                        
                        strparam += fnconcat("PackingCost", OleDbTypeNumeric, txtPackingCost.value, 1);
                        strparam += fnconcat("InDirectExpensesPrecent", OleDbTypeNumeric, txtInDirectExpenses.value, 1);
                        strparam += fnconcat("InDirectExpensesValue", OleDbTypeNumeric, txtInDEAmount.value, 1);
                        strparam += fnconcat("NettCost", OleDbTypeNumeric, txtNettCost.value, 1);
                        strparam += fnconcat("ListPrice", OleDbTypeNumeric, txtListPrice.value, 1);
                        strparam += fnconcat("MarginPrecent", OleDbTypeNumeric, txtMargin.value, 1);
                        strparam += fnconcat("Margin", OleDbTypeNumeric, txtMarginValue.value, 1);
                        
                        ////strparam += fnconcat("CostPrice" , OleDbTypeNumeric  , txtProductCostPerBaseUOM.value,1);
                        ////strparam += fnconcat("Trans_CostPrice", OleDbTypeNumeric, txtProductCostPerUnit.value,1);
                        strparam +=fnconcat("Approved", OleDbTypeBoolean, chkIsApproved.checked, 1);
                        strparam +=fnconcat("ApprovedDate",  OleDbTypeDBDate, txtApprovaldate.value, 1);
                        strparam += fnconcat("CreatedOn" , OleDbTypeDate, "pCDT",1);
                        strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger  , "pEID",1);
                        strparam += fnconcat("UpdatedOn" , OleDbTypeDate  , "",1);
                        strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeInteger  , "",0);
                        return strparam;
                        break;
                     
                case "update":
                
                        ModeFlag=true;
                        ModeF=1;
                        
                        strparam += fnconcat("PreCostingID" , OleDbTypeBigInt  ,hidid.value,1);
                        strparam += fnconcat("BranchID" , OleDbTypeInteger  , "pBranchID",1);
                        strparam += fnconcat("Year" , OleDbTypeInteger  , "pYear",1);
                        strparam += fnconcat("No" , OleDbTypeInteger  , hidNo.value,1);
                        strparam += fnconcat("Date" , OleDbTypeDBDate  , txtDate.value,1);
                        strparam += fnconcat("ItemID" , OleDbTypeInteger  ,txtItemID.value,1);
                        strparam += fnconcat("DesignID" , OleDbTypeBigInt  ,cboDesignNo.value,1);
                        strparam += fnconcat("DesignQuantity" , OleDbTypeNumeric  , hidTransTargetQty.value,1);      
                        strparam += fnconcat("Trans_DesignQuantity" , OleDbTypeNumeric  , txtTargetQty.value,1);
                        strparam += fnconcat("Trans_UOMID" , OleDbTypeInteger  , hidDesignUOMID.value,1);
                        ////strparam += fnconcat("SPGravity" , OleDbTypeNumeric  , txtDesignSPGravity.value,1);
                        strparam += fnconcat("TotalRawMaterialCost" , OleDbTypeNumeric  , txtRawMaterialCost.value,1);
                        strparam += fnconcat("ProcessLossPercent" , OleDbTypeNumeric  , txtProcessLossPercent.value,1);
                        strparam += fnconcat("ProcessLossAmount" , OleDbTypeNumeric  , txtPLPercentValue.value,1);
                        strparam += fnconcat("DirectExpensesPrecent" , OleDbTypeNumeric  , txtDirectExpenses.value,1);
                        strparam += fnconcat("TotalDirectExpenses", OleDbTypeNumeric, txtDirectExpensesValue.value, 1);

                        strparam += fnconcat("ConsumableCost", OleDbTypeNumeric, txtConsumableCost.value, 1);
                        strparam += fnconcat("OtherExpenses", OleDbTypeNumeric, txtOtherExpenses.value, 1);

                        strparam += fnconcat("GrandTotal", OleDbTypeNumeric, txtGrandTotal.value, 1);

                        strparam += fnconcat("PackingCost", OleDbTypeNumeric, txtPackingCost.value, 1);
                        strparam += fnconcat("InDirectExpensesPrecent", OleDbTypeNumeric, txtInDirectExpenses.value, 1);
                        strparam += fnconcat("InDirectExpensesValue", OleDbTypeNumeric, txtInDEAmount.value, 1);
                        strparam += fnconcat("NettCost", OleDbTypeNumeric, txtNettCost.value, 1);
                        strparam += fnconcat("ListPrice", OleDbTypeNumeric, txtListPrice.value, 1);
                        strparam += fnconcat("MarginPrecent", OleDbTypeNumeric, txtMargin.value, 1);
                        strparam += fnconcat("Margin", OleDbTypeNumeric, txtMarginValue.value, 1);

                        
                        
                        //strparam += fnconcat("GrandTotal" , OleDbTypeNumeric  , txtGrandTotal.value,1);
                        ////strparam += fnconcat("CostPrice" , OleDbTypeNumeric  , txtProductCostPerBaseUOM.value,1);
                        ////strparam += fnconcat("Trans_CostPrice", OleDbTypeNumeric, txtProductCostPerUnit.value,1);
                        strparam +=fnconcat("Approved", OleDbTypeBoolean, chkIsApproved.checked, 1);
                        strparam +=fnconcat("ApprovedDate",  OleDbTypeDBDate, txtApprovaldate.value, 1);
                        strparam += fnconcat("CreatedOn" , OleDbTypeDate, "",1);
                        strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger  , "",1);
                        strparam += fnconcat("UpdatedOn" , OleDbTypeDate  , "pCDT",1);
                        strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeInteger  , "pEID",0);
                        return strparam;
                        break;
                case "delete":
                    ModeFlag=true;
                    strparam = fnconcat("PreCostingID", OleDbTypeBigInt, hidid.value, 0);
                    return strparam+ "^" + hidNo.value;
                    break;
                case "Search":
                    return "../Search/Search2005.aspx?tgnm=sr_PreCosting";
                    break;
                case "Report":
                    window.open("../Reports/Rp_Precosting_Register.aspx");
                    break;
                case "print":
                    window.open("../Reports/RP_PreCosting.aspx?ID="+hidid.value);
                    break;

            }

}
     
        
function fnInsert(result)
{ 
    var lblMsg=document.getElementById("lblmsg");
    
    var divaadd=document.getElementById("divadd");
    document.getElementById("lblAlertMsg").innerText="";

    if(result== -1  ||  result==-100)
    {
        fnDisErr("PreCosting",result, "Insertion", "Inserted" ,lblMsg );
        divadd.style.display ="table-cell";
    }
    else
    {
        if(result.indexOf(":")!="-1")
        {
            var strSplit = result.split(":");
            result = strSplit[0];
    
            if(fnIsValidNumber(strSplit[1])==true)
            {
                lblMsg.innerHTML ="<b>PreCosting :"+ strSplit[1]+ " </b>  Successfully Saved.\n";
                hidid.value =  strSplit[0];
                //fnDisErr("PreCosting",result, "Insertion", "Inserted" ,lblMsg );
                fnAddctrlSetting();
                fnLockControls();
                //fnPrintDisable();
            }
            else
            {
                lblMsg.innerText=result;
                divadd.style.display ="table-cell";
            }
        }
        else
        {
            lblMsg.innerText=result;
            divadd.style.display ="table-cell";
        }
    }
}
          

function fnUpdate(result)
{
    fnElements();
    var strResultDis = result;
    lblMsg=document.getElementById("lblmsg");
    
    var divamod=document.getElementById("divmod");
    document.getElementById("lblAlertMsg").innerText="";
    
    if(result=="1")
    {
        fnDisErr("PreCosting", result, "Updation", "Updated",lblMsg  );
        fnctrlSetting();
        fnLockControls();
        //fnPrintDisable();
    }
    else
    {
        if (fnIsValidNumber(result) == true) {
            fnDisErr("PreCosting", result, "Updation", "Updated", lblMsg);
            divamod.style.display = "table-cell";
        }
        else
        {
            lblMsg.innerText = strResultDis;
            divamod.style.display = "table-cell";
        }
    }
}

function fnLockControls()
{
    fnElements();    
    btnPDRefresh.disabled=true;
    btnGoProductDesign.disabled=true;
    txtProcessLossPercent.disabled=true;
    txtDirectExpenses.disabled=true;
    txtInDirectExpenses.disabled=true;
    cboDesignNo.disabled=true;
    btnShowAllDesigns.disabled=true;
    txtPartNumber.disabled=true;
    btnOpenRawMaterialCost.disabled=true;
}

function fnDelete(result)
{
    lblMsg=document.getElementById("lblmsg");
    document.getElementById("lblAlertMsg").innerText="";
    fnDelDisErr("PreCosting", result, "Deletion", "Deleted",lblMsg  );
    fnLockControls();
    fnPrintDisable();
}

    
function fnclear()
{    

    fnElements();
    
    if(ModeFlag==false)
    {
        hidid.value="0";
        //pnlDesignNos.style.display=""table-cell";
//        if(cboDesignNo!=null) 
//        {
//            var len = cboDesignNo.options.length;
//            for(i=len-1; i>=0; i--)
//            {
//                if(cboDesignNo.options[i].value!=-1)
//                    cboDesignNo.options.remove(i);
//            }
//        }
        txtDate.value=hidDate.value;
        txtPartNumber.value="";
        txtItemID.value="";
        txtItem.value="";
        txtProcessLossPercent.value="";
        
        txtProcessLossPercent.disabled=false;
        
        hidBaseItemUOMID.value="";
        hidBaseItemUOMName.value="";
        hidBaseItemUOMScale.value="";
        txtDirectExpenses.value="";
        txtInDirectExpenses.value=hidIndirectExpenses.value;
    
        txtDirectExpenses.disabled=false;
        txtInDirectExpenses.disabled=false;
    
        txtGrandTotal.value="";
        txtTargetQty.value="";
        hidTransTargetQty.value="";
        txtRawMaterialCost.value="";
        ////        txtProductCostPerUnit.value="";
        
        hidBaseItemID.value="";
        hidBaseItemCode.value="";
        
        txtPLPercentValue.value="";
        txtDirectExpensesValue.value="";
    //  hidIndirectExpenses.value="";
    //  hidExciseDuty.value="";
    //  hidEdCess.value="";
    //  hidHSecCess.value="";

        //txtDesignNo.value="";    
        hidDesignID.value="";
        hidDesignDate.value="";
        
        txtDesignUOM.value="";
        hidDesignUOMID.value="";
        ////        lblDesignUOM.innerText="";
        
        hidNo.value="";

        ////        txtProductCostPerBaseUOM.value="";
        ////        lblBaseUOM.innerText="";
        ////        txtDesignSPGravity.value="";
        chkIsApproved.checked = false;
        chkIsApproved.disabled=false;
        txtApprovaldate.value = "";
        txtConsumableCost.value = "";
        txtOtherExpenses.value = "";
        txtPackingCost.value = "";
        txtInDEAmount.value = "";
        txtNettCost.value = "";
        txtListPrice.value = "";
        txtMargin.value = "";
        txtMarginValue.value = "";
        txtInDirectExpenses.value="";
        fnusctrl_Clear();
        ModeFlag=true;             
        postBackHiddenField(ctrlBasestr+"hidSessclr");
        
    }
    fnusctrl_Clear();
    fnPrintDisable();
    
}
            
function fnFormatGrid()
{
    fnload(1);
}
     
function fnGeneral()
{
  
}   
function fnOpenPopUp(selindex)
{

}          


function fnChangeText(flag)
{
    fnElements();    
    
    if(flag==1)
    {
        txtPLPercentValue.value = parseFloat(txtRawMaterialCost.value) * (parseFloat(txtProcessLossPercent.value)/100);
    }
    
    if(flag==2)
    {
        txtDirectExpensesValue.value = parseFloat(txtTargetQty.value) * parseFloat(txtDirectExpenses.value);
    }

    if (txtConsumableCost.value == "")
        txtConsumableCost.value = 0;
    if (txtOtherExpenses.value == "")
        txtOtherExpenses.value = 0;

    txtPLPercentValue.value = custRound(txtPLPercentValue.value, 2);
    txtProcessLossPercent.value = custRound(txtProcessLossPercent.value, 2);
    txtDirectExpensesValue.value = custRound(txtDirectExpensesValue.value, 2);
    txtDirectExpenses.value = custRound(txtDirectExpenses.value, 2);
    txtConsumableCost.value = custRound(txtConsumableCost.value, 2);
    txtOtherExpenses.value = custRound(txtOtherExpenses.value, 2);
    txtPackingCost.value = custRound(txtPackingCost.value, 2);
    txtGrandTotal.value = custRound(txtGrandTotal.value, 2);
    txtInDEAmount.value = custRound(txtInDEAmount.value, 2);
    txtNettCost.value = custRound(txtNettCost.value, 2);
    txtInDirectExpenses.value = custRound(txtInDirectExpenses.value, 2);

    txtGrandTotal.value = parseFloat(txtRawMaterialCost.value) + parseFloat(txtPLPercentValue.value) + parseFloat(txtDirectExpensesValue.value) + parseFloat(txtConsumableCost.value) + parseFloat(txtOtherExpenses.value);
    txtInDEAmount.value = (parseFloat(txtGrandTotal.value) +  parseFloat(txtPackingCost.value)) * (parseFloat(txtInDirectExpenses.value) / 100);
    txtNettCost.value = parseFloat(txtGrandTotal.value) + parseFloat(txtInDEAmount.value) + parseFloat(txtPackingCost.value);
    txtMarginValue.value = parseFloat(txtListPrice.value) - parseFloat(txtNettCost.value);
    txtMargin.value = parseFloat(txtMarginValue.value) / parseFloat(txtListPrice.value) * 100;
    
    txtGrandTotal.value = custRound(txtGrandTotal.value, 2);
    txtInDEAmount.value = custRound(txtInDEAmount.value, 2);
    txtNettCost.value = custRound(txtNettCost.value, 2);
    txtMarginValue.value = custRound(txtMarginValue.value, 2);
    txtMargin.value = custRound(txtMargin.value, 2);
    
    txtPLPercentValue.value = custRound(txtPLPercentValue.value,2);
    txtDirectExpensesValue.value = custRound(txtDirectExpensesValue.value,2);
    txtGrandTotal.value = custRound(txtGrandTotal.value, 2);
    
    ////    txtProductCostPerUnit.value = custRound(txtProductCostPerUnit.value,2);
    
    if(trimAll(txtItemID.value)=="")
    {
        if(hidBaseItemUOMID.value != hidDesignUOMID.value)
        {
            var strParam="";
            if(hidDesignUOMID.value == 1)
            {
                strParam = "1,0";
                ////+ txtProductCostPerUnit.value + "," + txtDesignSPGravity.value;
            }
            else
            {
                strParam = "2,0";
                //// + txtProductCostPerUnit.value + "," + txtDesignSPGravity.value;
            }
            
            fnCallWSParam("SearchList",strParam,"GetConvUOMResult","fnGetCostPerBaseUOM");
        }
        else
        {
            txtPartNumber.focus();
            alert("Select Part Number");
            return false;
            
        }
    }
    else
    {
        ////txtProductCostPerBaseUOM.value = txtProductCostPerUnit.value;
        postBackHiddenField(pageCtrlStr+'hidPLDRChange');
    }
}

function fnGetCostPerBaseUOM(result)
{
    var strSplit=result.split("^");
    if(strSplit.length>1)
    ////        txtProductCostPerBaseUOM.value = strSplit[1];

    ////    txtProductCostPerBaseUOM.value = custRound(txtProductCostPerBaseUOM.value,2);
    postBackHiddenField(pageCtrlStr+'hidPLDRChange');
}


function fnBaseItemClear()
{
    fnElements();
    
//    var len = cboDesignNo.options.length;
//    for(i=len-1; i>=0; i--)
//    {
//        if(cboDesignNo.options[i].value!="-1")
//            cboDesignNo.options.remove(i);
//    }
    
    txtItem.value="";
    txtProcessLossPercent.value="";
    hidBaseItemUOMID.value="";
    hidBaseItemUOMName.value="";
    hidBaseItemUOMScale.value="";
    txtGrandTotal.value="";
    txtTargetQty.value="";
    hidTransTargetQty.value="";
    txtRawMaterialCost.value="";
    ////    txtProductCostPerUnit.value="";
    hidBaseItemID.value="";
    hidBaseItemCode.value="";
    txtPLPercentValue.value="";
    txtDirectExpensesValue.value="";
    btnShowAllDesigns.value="Show InActive";
    
    postBackHiddenField(pageCtrlStr+'hidBaseItemClear');
}


function fnSelectBaseItem() {
    
    fnElements();    
    if(trimAll(txtPartNumber.value)=="")
    {  
        alert("Enter Part Number");
        return false;
    }
    else
    {
     //   
        
        var Itemcode = new Array();
        var strtxt=txtPartNumber.value;
        Itemcode = strtxt.split(",");
        if (Itemcode.length > 1)
        {
        
            txtPartNumber.value = Itemcode[0];
            txtItem.value = Itemcode[1];
            hidBaseItemID.value = txtItemID.value;
            hidBaseItemCode.value = Itemcode[0];

            var strParam = "";
            strParam = fnconcat("ItemID", OleDbTypeVarChar, txtItemID.value, 0);
            fnCallWS("PreCostingService", strParam, "fn_GetFinishSemiFinishUOM", "fn_RetBaseItemUOMDet");
        }
     //   fnBaseItemClear();
    }
}


function fn_RetBaseItemUOMDet(result)
{
    

    fnElements();
    var stritemdet = result;
    var stritems = stritemdet.split("^");
    if (stritems.length !=0)
    {
        hidBaseItemUOMID.value = stritems[1];
        hidBaseItemUOMName.value = stritems[0];
        hidBaseItemUOMScale.value = stritems[2];
        
        postBackHiddenField(pageCtrlStr+'hidLoadDesignNos');
        
    }
}


function fnValidateFinishSemiFinish()
{
    fnElements();
    var strerrmsg="";
    if(trimAll(txtItemID.value)=="")
        strerrmsg+="Base PartNumber \n";

    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        txtPartNumber.focus();
        return false;
    }
    else
        return true;
}


function fnClearBasePartNumber()
{
    fnElements();   
    if(trimAll(txtPartNumber.value)=="")
    {
        fnBaseItemClear();
        
        txtItem.value = "";
        hidBaseItemID.value="";
        hidBaseItemCode.value="";
    }
}


function fnGoProductDesign()
{
    fnElements();
    
    if(cboDesignNo.value!="-1" && cboDesignNo.value!="")
    {
        window.open('TN_ProductDesign.aspx?IsPopup=1&PreCostFlag=1&id=' + cboDesignNo.value,'codewindow','scrollbars=yes,height=600,width=800,status=1');
    }
    else
        alert('Please select Design No');
    
    return false;
}

function fnRefreshProductDesign()
{
    fnElements();
    
    if(cboDesignNo.value!="-1" && cboDesignNo.value!="")
    {
        postBackHiddenField(pageCtrlStr+'hidDesignChange');
    }
    else
        alert('Please select Design No');
        
    return false;
}

function fnDesignno()
{         
    postBackHiddenField(pageCtrlStr+'hidDesignChange');    
    fnElements();
    if (cboDesignNo.value != -1)
    postBackHiddenField(pageCtrlStr+'hidLoadDesignNos');    
   
}
        
        
function fnRMCOpenClose(flag)
{
    
    fnElements();
    hidRawMaterialOpen.value=1;
    if(flag==1)
        pnlRawMetrialCost.style.display="table-cell";
    else
        pnlRawMetrialCost.style.display="none";
    
    return true;
}


function fnPMCOpenClose(flag)
{
    fnElements();
    if(flag==1)
        pnlPackingMetrialCost.style.display="table-cell";
    else
        pnlPackingMetrialCost.style.display="none";
    
    return false;
}

//function fnChangeInDirExpenses()
//{
//    postBackHiddenField(pageCtrlStr+'hidInDirExpensesChange');
//}


function fnShowAllDesign()
{
    if(trimAll(txtPartNumber.value)=="")
    {
        alert('Choose Base Item PartNumber');
        return false;
    }
    return true;
}

function ApprovalChecked()
{
   fnElements();
   
   if(chkIsApproved.checked == true)
    {
       btnAppDate.disabled = false;
       
    }
    else
    {
       btnAppDate.disabled = true;
       txtApprovaldate.value="";
    }
}

function fnOnBlur(txtRate) {
    txtRate.value = custRound(txtRate.value, RatePrecision);
    
//    var gvwRawMetrialCost = document.getElementById(ctrlBasestr + "gvwRawMetrialCost");
//    var strerrmsg = "";
//    for (inti = 1; inti < gvwRawMetrialCost.rows.length; inti++) {
//        if ((inti + 1) < 10)
//            strPrefix = "gvwRawMetrialCost_ctl0";
//        else
//            strPrefix = "gvwRawMetrialCost_ctl";

//        txtRate = document.getElementById(ctrlBasestr + strPrefix + (inti + 1) + "_txtRate");
//        gvwRawMetrialCost.rows(inti).cells(6).innerText = txtRate.value;
//        txtRate.value = custRound(txtRate.value, RatePrecision);

////        Gridstrparam += fnconcat("AbbidavitID", OleDbTypeBigInt, strAbbidavitID, 1);
////        Gridstrparam += fnconcat("Attribute_DDLID", OleDbTypeInteger, strAttribute_DDLID, 1);
////        Gridstrparam += fnconcat("Abbidavit", OleDbTypeNumeric, txtAbbidavit.value, 0);
////        Gridstrparam += "^";
//    }
}
