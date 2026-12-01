// JScript File

var strService="ProductDesignService";
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_";
var ctrlstrgrid=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
var ctrlStage=masterctrl +"_" + contentholder+"_" + "FIFTHLEVEL" +"_" +"SECONDLEVEL" +"_";
var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
var ctrlBasestr=masterctrl +"_" + contentholder+"_";


var txtDesignNo;
var txtDate;
var txtItemID;
var txtPartNumber;
var txtItem;
var txtTargetQty;
var txtProcessLossPercent;
var gv_ID;
var hidqtyoverridable;
var ModeF="";
var hidreateoverride;
var hidDate;
var hidid;

var hidBaseItemUOMID;
var hidBaseItemUOMName;
var hidBaseItemUOMScale;
var hidProcessLossPercent;
var txtUOM;
var chkIsActive;
var txtTargetQty;
var pnlIsActive;

var hidBaseItemID;
var hidBaseItemCode;
var cboUOM;
var hidBaseItemSPGravity;
var hidBaseTransQty;

var txtSPGravity;
var txtQualityStdRef;
var txtDirectExpenses;

var chkIsApproved;
var txtApprovaldate;
var btnAppDate;
var hidExistAppDesignNo;
var divAppDate;
var hidApproval;
var hidIsExistAppDesign;
// -- New Part Number Related Ctrl -- //        
var pnlPartNumber;
var lblItems;
var lblItemStock;
var hidNewItemID;
var hidNewPartNumber;
var hidOLDItemID;
var hidOLDPartNumber;
var hidStockFlag;
var btnOk1;
var btnCancel1;
// -- New Part Number Related Ctrl -- //

//var hidStageID;

function fnservice()
{
    return strService;
}

function fnElements()
{
    
    hidqtyoverridable=document.getElementById(pageCtrlStr+"hidqtyoverridable");
    txtDesignNo=document.getElementById(pageCtrlStr+"txtDesignNo");
    txtDate=document.getElementById(pageCtrlStr+"txtDate");
    txtPartNumber=document.getElementById(pageCtrlStr+"usrctrlPartNumber_txtsearch");
    txtItemID=document.getElementById(pageCtrlStr+"usrctrlPartNumber_id");
    txtItem=document.getElementById(pageCtrlStr+"txtItem");
    txtTargetQty=document.getElementById(pageCtrlStr+"txtTargetQty");
    txtProcessLossPercent=document.getElementById(pageCtrlStr+"txtProcessLossPercent");
    gv_ID=document.getElementById(ctrlstrgrid+"GV_IdeaGrid");
    gv_Stage=document.getElementById(ctrlStage+"GV_IdeaGrid");
    
    hidreateoverride=document.getElementById(pageCtrlStr+"hidreateoverride");
    hidDate=document.getElementById(pageCtrlStr+"hiddate");
    hidid=document.getElementById(pageCtrlStr+"hidid");
    hidBaseItemUOMID=document.getElementById(pageCtrlStr+"hidBaseItemUOMID");
    hidBaseItemUOMName=document.getElementById(pageCtrlStr+"hidBaseItemUOMName");
    hidBaseItemUOMScale=document.getElementById(pageCtrlStr+"hidBaseItemUOMScale");
    //txtUOM=document.getElementById(pageCtrlStr+"txtUOM");
    txtTargetQty=document.getElementById(pageCtrlStr+"txtTargetQty");
    hidProcessLossPercent=document.getElementById(pageCtrlStr+"hidProcessLossPercent");
    chkIsActive=document.getElementById(pageCtrlStr+"chkIsActive");
    pnlIsActive=document.getElementById(pageCtrlStr+"pnlIsActive");
    hidBaseItemID=document.getElementById(pageCtrlStr+"hidBaseItemID");
    hidBaseItemCode=document.getElementById(pageCtrlStr+"hidBaseItemCode");
    hidBaseItemSPGravity=document.getElementById(pageCtrlStr+"hidBaseItemSPGravity");
    cboUOM=document.getElementById(pageCtrlStr+"cboUOM");
    hidBaseTransQty=document.getElementById(pageCtrlStr+"hidBaseTransQty");
    txtSPGravity=document.getElementById(pageCtrlStr+"txtSPGravity");
    txtQualityStdRef=document.getElementById(pageCtrlStr+"txtQualityStdRef");
    txtDirectExpenses=document.getElementById(pageCtrlStr+"txtDirectExpenses");
    
    btnAppDate = document.getElementById("btnAppDate");
    chkIsApproved = document.getElementById(pageCtrlStr+"chkIsApproved");
    txtApprovaldate = document.getElementById(pageCtrlStr+"txtApprovaldate");
    hidExistAppDesignNo = document.getElementById(pageCtrlStr+"hidExistAppDesignNo");
    divAppDate = document.getElementById(pageCtrlStr+"divAppDate");
    hidApproval = document.getElementById(pageCtrlStr+"hidApproval");
    hidIsExistAppDesign = document.getElementById(pageCtrlStr+"hidIsExistAppDesign");
     // -- New Part Number Related Ctrl -- //    
    btnCancel1 = document.getElementById(pageCtrlStr + "btnCancel1");
    btnOk1 = document.getElementById(pageCtrlStr + "btnOk1");
    hidSessionId = document.getElementById(pageCtrlStr + "hidGID");
   // -- New Part Number Related Ctrl -- //    
    
//    hidStageID=document.getElementById(pageCtrlStr+"hidStageID");
}


function fnvalidate()
{ 
    var strerrmsg="";
    if(fnRestrictSplChars()==false)
        return false;
          
    fnElements();

    if(trimAll(txtDesignNo.value)=="")
        strerrmsg="Design No \n";

    if(trimAll(txtDate.value)=="")
        strerrmsg="Date \n";
        
    if(trimAll(txtItemID.value)=="")
        strerrmsg+="PartNumber \n";
        
    if(trimAll(cboUOM.value)==-1)
        strerrmsg+="UOM \n";
        
    if(trimAll(txtTargetQty.value)=="")
        strerrmsg+="Target Qty \n";
        
    if(trimAll(txtProcessLossPercent.value)=="")
        strerrmsg+="ProcessLoss Percent \n";
        
    if(trimAll(txtProcessLossPercent.value)!="")
    {
        if(txtProcessLossPercent.value<0 || txtProcessLossPercent.value >100 )
        {
             strerrmsg+="ProcessLoss Percent is not valid\n";
        }
    }
// Comment by Ramakrishnan 14-Jan-2012
//    if(hidBaseItemUOMID.value == "1" || hidBaseItemUOMID.value == "2")
//    {    
//        if(trimAll(txtSPGravity.value)=="")
//            strerrmsg+="SP.Gravity \n";
//    }
    
    if(trimAll(txtDirectExpenses.value)=="")
    {
        strerrmsg+="Direct Expenses\n";
    }
    
    if(trimAll(txtDirectExpenses.value)!="")
    {
        //if(txtDirectExpenses.value<=0 || txtDirectExpenses.value >100 )
        if(txtDirectExpenses.value<0)
        {
             strerrmsg+="Direct Expenses is not valid\n";
        }
    }
        
    if(trimAll(hidDate.value)!="" && trimAll(txtDate.value)!="" ) 
        if(fnCompareDt(txtDate.value,hidDate.value)==1)
            strerrmsg+="Date should be Less than or Equal to Current Date\n";
            
            
    if(trimAll(txtApprovaldate.value)!="") 
    {
        if(fnCompareDt(txtApprovaldate.value,hidDate.value)==1)
            strerrmsg+="Approved Date should be Less than or Equal to Current Date\n";
        else if(fnCompareDt(txtApprovaldate.value,txtDate.value)==2)
            strerrmsg+="Approved Date should be greater than or Equal to Master Formulation Date\n";
        
    }
            
            
    if(chkIsApproved.checked==true)
    {
        if(trimAll(txtApprovaldate.value)=="")
            strerrmsg+="Approved Date\n";
    }            
           
    if(gv_Stage.rows.length<=1 || gv_Stage==null )
        strerrmsg+="Stage Details \n";
        
    if(gv_ID.rows.length<=1 || gv_ID==null )
        strerrmsg+="Raw Material Details \n";
//    else
//    {
//        var Tot=0;
//        for(i=1;i<gv_ID.rows.length-1;i++)
//        {
//            Tot = Tot + parseFloat(gv_ID.rows(i).cells(8).innerText);
//        }
//        if(txtTargetQty.value!=Tot)
//            strerrmsg+="Sum of Used% and Target Qty should be same \n";
//    }     
   
    
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
    {
        if(hidIsExistAppDesign.value=="1" && chkIsApproved.checked==true)
        {
            if(!confirm("Design: " + hidExistAppDesignNo.value + " already approved for this item, do you want to change?"))
                return false;
        }
        return true;
    }
}


function fnChangeProcessPercent()
{   
    fnElements();
    if(trimAll(txtProcessLossPercent.value)!="")
        txtProcessLossPercent.value = custRound(txtProcessLossPercent.value,2);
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

                     if(updateChecking()==true)
                     {
                          
                        ModeFlag=true;
                        ModeF=1;
                        strparam += fnconcat("DesignID" , OleDbTypeBigInt  ,"",1);
                        strparam += fnconcat("DesignNo" , OleDbTypeVarChar  ,txtDesignNo.value,1);
                        strparam += fnconcat("ItemID" , OleDbTypeInteger  , txtItemID.value,1);
                        strparam += fnconcat("Date" , OleDbTypeDBDate  , txtDate.value,1);
                        strparam += fnconcat("DesignQuantity" , OleDbTypeNumeric  , hidBaseTransQty.value,1);      
                        strparam += fnconcat("ProcessLossPercent" , OleDbTypeNumeric  , txtProcessLossPercent.value,1);
                        strparam += fnconcat("Trans_DesignQuantity" , OleDbTypeNumeric  , txtTargetQty.value,1);
                        strparam += fnconcat("Trans_UOMID" , OleDbTypeInteger  , cboUOM.value,1);
                        strparam += fnconcat("SPGravity" , OleDbTypeNumeric  , txtSPGravity.value,1);
                        strparam += fnconcat("DirectExpences",OleDbTypeNumeric,txtDirectExpenses.value,1)
                        strparam += fnconcat("QualityStdRef" , OleDbTypeVarChar  , fnNewLineChar(txtQualityStdRef.value),1);
                        strparam += fnconcat("IsActive" , OleDbTypeBoolean , "True",1);
                        strparam += fnconcat("Approved" , OleDbTypeBoolean , chkIsApproved.checked,1);
                        strparam += fnconcat("ApprovedDate" , OleDbTypeDBDate , txtApprovaldate.value,1);
                        strparam += fnconcat("CreatedOn" , OleDbTypeDBDate  , "pCDT",1);
                        strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger  , "pEID",1);
                        strparam += fnconcat("UpdatedOn" , OleDbTypeDBDate  , "",1);
                        strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeInteger  , "",0);
                        
                        return strparam + "^" + hidSessionId.value;
                        break;
                     }
                     else
                     {
                        alert("Update the Grid Details");
                        return "";
                     }   
                case "update":
                     if(updateChecking()==true)
                     {
                          
                        ModeFlag=true;
                        ModeF=1;
                        strparam += fnconcat("DesignID" , OleDbTypeBigInt  ,hidid.value,1);
                        strparam += fnconcat("DesignNo" , OleDbTypeVarChar  ,txtDesignNo.value,1);
                        strparam += fnconcat("ItemID" , OleDbTypeInteger  , txtItemID.value,1);
                        strparam += fnconcat("Date" , OleDbTypeDBDate  , txtDate.value,1);
                        strparam += fnconcat("DesignQuantity" , OleDbTypeNumeric  , hidBaseTransQty.value,1);      
                        strparam += fnconcat("ProcessLossPercent" , OleDbTypeNumeric  , txtProcessLossPercent.value,1);
                        strparam += fnconcat("Trans_DesignQuantity" , OleDbTypeNumeric  , txtTargetQty.value,1);
                        strparam += fnconcat("Trans_UOMID" , OleDbTypeInteger  , cboUOM.value,1);
                        strparam += fnconcat("SPGravity" , OleDbTypeNumeric  , txtSPGravity.value,1);
                        strparam += fnconcat("DirectExpences",OleDbTypeNumeric,txtDirectExpenses.value,1)
                        strparam += fnconcat("QualityStdRef" , OleDbTypeVarChar  , fnNewLineChar(txtQualityStdRef.value),1);
                        strparam += fnconcat("IsActive" , OleDbTypeBoolean , chkIsActive.checked,1);
                        strparam += fnconcat("Approved" , OleDbTypeBoolean , chkIsApproved.checked,1);
                        strparam += fnconcat("ApprovedDate" , OleDbTypeDBDate , txtApprovaldate.value,1);
                        strparam += fnconcat("CreatedOn" , OleDbTypeDBDate  , "",1);
                        strparam += fnconcat("Created_ExecutiveID" , OleDbTypeInteger  , "",1);
                        strparam += fnconcat("UpdatedOn" , OleDbTypeDBDate  , "pCDT",1);
                        strparam += fnconcat("Updated_ExecutiveID" , OleDbTypeInteger  , "pEID",0);
                        
                        return strparam + "^" + hidSessionId.value;
                        break;
                     }
                     else
                     {
                        alert("Update the Grid Details");
                        return "";
                     } 
                case "delete":
                    ModeF=1;
                    ModeFlag=true;
                    strparam = fnconcat("DesignID", OleDbTypeBigInt, hidid.value, 0);
                    return strparam + "^" + hidSessionId.value;
                    break;
                case "Search":
                    return "../Search/Search2005.aspx?tgnm=sr_ProductDesign";
                    break;
                case "Report":
                    window.open("../Reports/RP_MasterFormulation_Register.aspx");
                    break;
                    break;
                case "print":
                    window.open("../Reports/RP_ApprovedMasterFormulation.aspx?ID="+hidid.value);
                    break;
            case "clear":
                return hidSessionId.value;
                break;
            }

}
     
function updateChecking()
{
      fnGridElements();
      if(trimAll(txtitem.value)=="")
      return true;
      else
      return false;
}

     
        
        
function fnInsert(result)
{ 
    var divaadd=document.getElementById("divadd");
    document.getElementById("lblAlertMsg").innerText="";
    
    if(result== -1  ||  result==-100)
    {
        divadd.style.display ="table-cell";
    }

    var lblMsg=document.getElementById("lblmsg");
    fnDisErr("Master Formulation",result, "Insertion", "Inserted" ,lblMsg );
//    fnPrintDisable();
}
          

function fnUpdate(result)
{
    var divamod=document.getElementById("divmod");
    document.getElementById("lblAlertMsg").innerText="";
    
    if(result== -1  ||  result==-100)
    {
        divamod.style.display ="table-cell";
    }

    lblMsg=document.getElementById("lblmsg");
    fnDisErr("Master Formulation", result, "Updation", "Updated",lblMsg  );
//    fnPrintDisable();
}

function fnDelete(result)
{
    lblMsg=document.getElementById("lblmsg");
    document.getElementById("lblAlertMsg").innerText="";
    
    fnDelDisErr("Master Formulation", result, "Deletion", "Deleted",lblMsg  );

}

    
function fnclear()
{    
    fnElements();
    
    if(ModeFlag==true) 
    {
        txtPartNumber.disabled=true;
        txtItemID.disabled=true;
        cboUOM.disabled=true;
//        hidStageID.value = "";
    }
    
    if(ModeFlag==false) 
    {
        hidid.value="0";
        txtDesignNo.value="";
        txtDate.value=hidDate.value;
        txtPartNumber.value="";
//        hidStageID.value = "";
        txtItemID.value="";
        txtItem.value="";
        txtTargetQty.value="";
        txtProcessLossPercent.value=hidProcessLossPercent.value;
        //txtUOM.value="";
        
        hidBaseItemUOMID.value="";
        hidBaseItemUOMName.value="";
        hidBaseItemUOMScale.value="";
        hidBaseItemSPGravity.value="";
                
        hidBaseItemID.value="";
        hidBaseItemCode.value="";
        hidBaseTransQty.value="";
//        hidStageID.value.value="";
        txtSPGravity.value = "";
        txtDirectExpenses.value="";
        txtPartNumber.disabled=false;
        txtDirectExpenses.disabled=false;
        txtItemID.disabled=false;
        cboUOM.disabled=false;

        txtDesignNo.disabled=false;
        txtProcessLossPercent.disabled = false;
        
        txtQualityStdRef.value = "";
        
        chkIsApproved.checked = false;
        divAppDate.style.display = "none";
        
        if(hidApproval.value=="0") 
            chkIsApproved.disabled=true;
        else
            chkIsApproved.disabled=false;
            
        txtApprovaldate.value = "";

        postBackHiddenField(ctrlBasestr+"hidSessclr");
        
    }
//                    GridBtnAdd =document.getElementById( ctrlstrgrid + "GridView_btnAdd");
//                    GridBtnAdd.style.display="none";
//                    GridBtnClear=document.getElementById( ctrlstrgrid + "btnClear");
//                    GridBtnClear.style.display="none";

     var  GridBtnAdd =document.getElementById( ctrlstrgrid + "GridView_btnAdd");
     if(GridBtnAdd!=null)
     GridBtnAdd.style.display="none";
     
     var GridBtnUpdate =document.getElementById( ctrlstrgrid + "GridView_btnUpdate");
     if(GridBtnUpdate!=null)
     GridBtnUpdate.style.display="none";
     
     var GridBtnClear=document.getElementById( ctrlstrgrid + "btnClear");
     if(GridBtnClear!=null)
     GridBtnClear.style.display="none";
     
     var  StageBtnAdd =document.getElementById( ctrlStage + "GridView_btnAdd");
     if(StageBtnAdd!=null)
     StageBtnAdd.style.display="none";
     
     var StageBtnUpdate =document.getElementById( ctrlStage + "GridView_btnUpdate");
     if(StageBtnUpdate!=null)
     StageBtnUpdate.style.display="none";
     
     var StageBtnClear=document.getElementById( ctrlStage + "btnClear");
     if(StageBtnClear!=null)
     StageBtnClear.style.display="none";

    
    for(i=0;i<gv_ID.rows.length;i++)
    {
        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length - 1].style.display = "none";
        gv_ID.rows[i].cells[gv_ID.rows[i].cells.length - 2].style.display = "none";
    }
    
     for(i=0;i<gv_Stage.rows.length;i++)
    {
         gv_ID.rows[i].cells[gv_ID.rows[i].cells.length - 1].style.display = "none";
         gv_ID.rows[i].cells[gv_ID.rows[i].cells.length - 2].style.display = "none";
    }
    
    //btn_item.style.display="none";
    gv_ID.disabled=true;
    gv_Stage.disabled=true;
    
   var divaadd=document.getElementById("divadd");
   divadd.style.display ="table-cell";
   fnusctrl_Clear();
}
            
function fnFormatGrid()
{
        
    var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
    var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
    if(trimAll(hid_GridFormat.value)!="")
        {
            var strData =hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
            fnFormatIdeaGrid(ctrlstrgrid+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
        }

        var hidGridFormatStage = document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormatStage");
        if (trimAll(hidGridFormatStage.value) != "") {
            var strData = hidGridFormatStage.value //"4$C$0~5$U$1~8$C$1";
            fnFormatIdeaGrid(ctrlStage + "GV_IdeaGrid", strData, RatePrecision);
             }
    var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
    if(hidActiveCtrlColorReQ.value=="1")
        fn_SetCtrlColors();
    fnload(1);
}
     
function fnGeneral()
{
  
}   
function fnOpenPopUp(selindex)
{

}          



function fnSelectBaseItem()
{
    fnElements();
    fnGridElements();
    if(trimAll(txtPartNumber.value)=="")
    {  
        alert("Enter Part Number");
        return false;
    }
    else
    {
        fnBaseItemClear();
        // -- New Part Number Related Ctrl -- //    
        
        var Itemcode = new Array();
        var strtxt=txtPartNumber.value;
        Itemcode = strtxt.split(",");
        if (Itemcode.length > 1) {
            txtPartNumber.value = Itemcode[0];
            txtItem.value = Itemcode[1];
            hidBaseItemID.value = txtItemID.value;
            hidBaseItemCode.value = Itemcode[0];
            hidBaseTransQty.value = txtTargetQty.value;
            if (Itemcode[2] == txtItemID.value) {
                var strParam = "";
                strParam = fnconcat("ItemID", OleDbTypeVarChar, txtItemID.value, 0);
                fnCallWS("ProductDesignService", strParam, "fn_GetFinishSemiFinishUOM", "fn_RetBaseItemUOMDet");
            }
            else {
                pnlPartNumber.style.display = "table-cell";
                lblItems.innerText = "Selected Part No '" + Itemcode[0] + "' is now available as New Part No '" + Itemcode[3] + "' \nIf you want to switch to New Part No'" + Itemcode[3] + "' \nPress OK"

                hidNewItemID.value = Itemcode[2];
                hidNewPartNumber.value = Itemcode[3];
                hidOLDItemID.value = txtItemID.value;
                hidOLDPartNumber.value = Itemcode[0];
                if (hidStockFlag.value == "1") {
                    btnCancel.style.display = "none";
                    btnOk.style.display = "none";
                    btnCancel1.style.display = "none";
                    btnOk1.style.display = "none";
                    strParam = txtItemID.value + ',' + Itemcode[2];
                    SearchList.fn_GetItemStock(strParam, fnReturnItemStock1);
                }
                else {
                    btnCancel.style.display = "none";
                    btnOk.style.display = "none";
                    btnCancel1.style.display = "table-cell";
                    btnOk1.style.display = "table-cell";
                }
            }
        }
        // -- New Part Number Related Ctrl -- //    
        
    }
}


function fn_RetBaseItemUOMDet(result)
{

    fnElements();
    var stritemdet = result;
    var strUOMs = stritemdet.split("^");
    if (strUOMs.length !=0)
    {
        hidBaseItemUOMName.value = strUOMs[0];
        hidBaseItemUOMID.value = strUOMs[1];
        hidBaseItemUOMScale.value = strUOMs[2];
        hidBaseItemSPGravity.value = strUOMs[3];
        //txtUOM.value =  strUOMs[0];
        hidExistAppDesignNo.value = strUOMs[4];
        hidIsExistAppDesign.value = strUOMs[5];
        
        
        if(hidBaseItemUOMID.value != "1" && hidBaseItemUOMID.value != "2")
        {
            txtTargetQty.value = 1;
            hidBaseTransQty.value = txtTargetQty.value;
        }
        txtDirectExpenses.value="";
//        hidStageID.value = "";
        postBackHiddenField(ctrlBasestr+"hidFillUOMs");
        txtProcessLossPercent.focus();
    }
}


function fnValidateFinishSemiFinish()
{
    fnElements();
    var strerrmsg="";
    if(trimAll(txtItemID.value)=="")
    {
        strerrmsg+="Base PartNumber \n";
        txtPartNumber.focus();
    }
    
    if(trimAll(txt_ItemStage_Id.value)=="")
     {  
             strerrmsg+="Stage\n";
             txt_ItemStage.focus();
     }    
    if(cboUOM.value==-1 || trimAll(cboUOM.value)=="")
    {
        strerrmsg+="UOM \n";
        cboUOM.focus();
    }

    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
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
        txtItem.value = "";
        fnBaseItemClear();
    }
}


function fnBaseItemClear()
{
    hidid.value="0";
    txtProcessLossPercent.value=hidProcessLossPercent.value;
    hidBaseItemUOMID.value="";
    hidBaseItemUOMName.value="";
    hidBaseItemUOMScale.value="";
    hidBaseItemSPGravity.value="";
    
    hidExistAppDesignNo.value = "";
    hidIsExistAppDesign.value = "0";
            
    hidBaseItemID.value="";
    hidBaseItemCode.value="";
    hidBaseTransQty.value="";
    
    txtTargetQty.value = "";
    hidBaseTransQty.value = txtTargetQty.value;
    
    var len = cboUOM.options.length;
    for(i=len-1; i>=0; i--)
    {
        if(cboUOM.options[i].value!=-1)
            cboUOM.options.remove(i);
    }

    //txtUOM.value="";
                    
    postBackHiddenField(ctrlBasestr+"hidBaseItemClear");
}


function fnChangeDDnTXT()
{
    fnElements();
    txtSPGravity.value = "";
    hidBaseTransQty.value = "";
    txtTargetQty.value = "";
    
    postBackHiddenField(ctrlBasestr+"hidBaseItemClear");
   
//    if(cboUOM.value!=-1)
//    {
//        fnUomConversion(hidBaseItemUOMID.value, cboUOM.value, dblQty, 0, hidBaseItemSPGravity.value, hidBaseItemUOMName.value, cboUOM.options[cboUOM.selectedIndex].text, 0, 0, 0, 1, 0, fnConvBaseUOMDataresult);
//    }
    
 
}



function fnConvBaseUOMDataresult(result)
{
    fnElements();
    var stritemdet = result;
    var stritems = stritemdet.split("^");
   
    if(result!="")
    {
        if (stritems.length !=0)
        {
            if(stritems[0]!=0)
                hidBaseTransQty.value = stritems[0];
        }   
    }
    
}



function ApprovalChecked()
{
   fnElements();
   
   if(chkIsApproved.checked == true)
    {
        //btnAppDate.disabled = false;
        divAppDate.style.display = "table-cell";   
    }
    else
    {
       //btnAppDate.disabled = true;
       divAppDate.style.display = "none";
       txtApprovaldate.value="";
    }
}
 // -- New Part Number Related Ctrl -- //    
function fnReturnItemStock1(result)
 {

    fnElements();
    lblItemStock.innerText ="";
    var stritemdet = result;
    var stritems = stritemdet.split("^");
    for (i = 0; i <= stritems.length - 1; i++) 
    {
        lblItemStock.innerText = lblItemStock.innerText + "\n" + stritems[i];
    }
    btnCancel1.style.display = "table-cell";
    btnOk1.style.display = "table-cell";
}
function fnPartnoSelect1(flagIndex)
 {
 
    fnGridElements();
    fnElements();
    if (flagIndex == 0) 
    {
        strParam = fnconcat("ItemID", OleDbTypeVarChar, hidOLDItemID.value, 0);
        fnCallWS("ProductDesignService", strParam, "fn_GetFinishSemiFinishUOM", "fn_RetBaseItemUOMDet");
            
    }
    else if (flagIndex == 1) 
    {
        txtItemID.value = hidNewItemID.value;
        txtPartNumber.value = hidNewPartNumber.value;
        fnCallWS("SearchList", hidNewItemID.value, "fnGetPartno", fndirectresultNew1)
        //strParam =fnconcat("ItemID" , OleDbTypeVarChar  , hidNewItemID.value,0);
    }

    pnlPartNumber.style.display = "none";
    hidNewItemID.value = "";
    hidNewPartNumber.value = "";
    hidOLDItemID.value = "";
    hidOLDPartNumber.value = "";
}
// -- New Part Number Related Ctrl -- //

function fndirectresultNew1(result) {

    fnElements();
    lblItemStock.innerText = "";
    var stritemdet = result;
    var stritems = stritemdet.split("^");
    if (stritems.length != 0) {
        txtPartNumber.value = stritems[1];
        txtItemID.value = stritems[0];
        fnSelectBaseItem();
    }
}
