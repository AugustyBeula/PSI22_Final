var ctrlstr=masterctrl +"_" + contentholder+"_" + "grdRMGrid" +"_";
var RpageCtrlStr=masterctrl +"_" + contentholder+"_" + "grdRMGrid"+ "_"+"SECONDLEVEL" +"_";
var RPageGridCtrl=masterctrl +"_" + contentholder+"_" + "grdRMGrid"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_";


var txtRPartNumber;
var txtRPartNumberID;
var txtRItemID;
var txtRUOM;
var txtRItemID;
var txtRItem;
var txtRDeliveryDate;
var txtRQty;
var txtRTransUOMID1;
var txtRTransUOMID;
var txtRBaseUOMName;
var txtRBaseUOMID;
var txtRTransQty;
var txtRUOMScale;
var txtRSPGravity;
var txtRBaseItemid;
var txtRRefDetailID;
var txtRStageName 
var txtRStageNameID 
var txtRStageCode ;
var txtRStageID ;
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

function fnRMGridElements()
{
    txtRPartNumber = document.getElementById(RPageGridCtrl + "txt_RPartNumber_txtsearch");
    txtRPartNumberID = document.getElementById(RPageGridCtrl + "txt_RPartNumber_id");

    txtRItemID = document.getElementById(RPageGridCtrl + "txt_RItemid");
    txtRItem = document.getElementById(RPageGridCtrl + "txt_RItem");
    txtRTransUOM = document.getElementById(RPageGridCtrl + "txt_RTransUOM_txtsearch");
    txtRTransUOMID = document.getElementById(RPageGridCtrl + "txt_RTransUOM_id");
    txtRTransUOMID1 = document.getElementById(RPageGridCtrl + "txt_RTransUomID");
    txtRQty = document.getElementById(RPageGridCtrl + "txt_RQty");
    txtRBaseUOMName = document.getElementById(RPageGridCtrl + "txt_RBaseUomName");
    txtRBaseUOMID = document.getElementById(RPageGridCtrl + "txt_RBaseUomID");
    txtRTransQty = document.getElementById(RPageGridCtrl + "txt_RTransQty");
    txtRUOMScale = document.getElementById(RPageGridCtrl + "txt_RUOMScale");
    txtRSPGravity = document.getElementById(RPageGridCtrl + "txt_RSPGravity");
    txtRBaseItemid = document.getElementById(RPageGridCtrl + "txt_RBaseItemid");
    txtRRefDetailID = document.getElementById(RPageGridCtrl + "txt_RRefDetailID");
    
    txtRStageName = document.getElementById(RPageGridCtrl + "txt_RStageName_txtsearch");
    txtRStageNameID = document.getElementById(RPageGridCtrl + "txt_RStageName_id");
    txtRStageCode = document.getElementById(RPageGridCtrl + "txt_RStageCode");
    txtRStageID = document.getElementById(RPageGridCtrl + "txt_RStageID");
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

function fnRMValidatePartNumber()
{
     
    fnRMGridElements();
    fnElements();
    var strAgainst = cboAgainst.value;
    
    if(cboBaseItems.value==-1)
    {
        alert('Select BaseItem');
        return false;
    }
    
    if(txtRStageNameID.value=="")
    {
        alert('Select Stage');
        return false;
    }
    
       
    txt_RParam = document.getElementById(RPageGridCtrl + "txt_RPartNumber_webfnparam");

    if(txtCustomerID.value=="")
        txt_RParam.value = ",'0',0,1,0,1," + hidRefnoPrefix.value + ",0";
    else
        txt_RParam.value = ",'0'," + txtCustomerID.value + ",1,0,1," + hidRefnoPrefix.value+ ",0";
    
    return true; 
}


function fnRMValidateUOM()
{
    var strerrmsg="";
    fnElements();
    fnRMGridElements();
    
    if(trimAll(txtRPartNumberID.value)=="") 
        strerrmsg+="Part Number\n";
    
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
    {
        var txt_Param=document.getElementById(RPageGridCtrl+"txt_RTransUOM_webfnparam");
        txt_Param.value=",'" + txtRPartNumberID.value + "'"
        return true;
    }
}


function fnRMSelectItem(SelIndex)
{
    
    fnRMGridElements();
    fnElements();
    
    if(SelIndex==1)
    {
        // -- New Part Number Related Ctrl -- //    
        
        var Itemcode = new Array();
        var strtxt=txtRPartNumber.value;
        Itemcode = strtxt.split(",");
        if (Itemcode.length > 1) {
            txtRItemID.value = txtRPartNumberID.value;
            txtRPartNumber.value = Itemcode[0];
            if (cboAgainst.value == 1)
                txtRBaseItemid.value = cboBaseItems.value;
            else {
                var strSplit = cboBaseItems.value.split("^");
                if (strSplit.length > 1) {
                    txtRBaseItemid.value = strSplit[0];
                    txtRRefDetailID.value = strSplit[1];
                }
            }

            if (Itemcode[2] == txtRPartNumberID.value) {

                var strParam = "";
                strParam = fnconcat("ItemID", OleDbTypeInteger, txtRPartNumberID.value, 0);
                fnCallWS("JobCardService", strParam, "GetItemData", fnRMGetItemData)
            }
            else {
                pnlPartNumber.style.display = "table-cell";
                lblItems.innerText = "Selected Part No '" + Itemcode[0] + "' is now available as New Part No '" + Itemcode[3] + "' \nIf you want to switch to New Part No'" + Itemcode[3] + "' \nPress OK"

                hidNewItemID.value = Itemcode[2];
                hidNewPartNumber.value = Itemcode[3];
                hidOLDItemID.value = txtRPartNumberID.value;
                hidOLDPartNumber.value = Itemcode[0];

                if (hidStockFlag.value == "1") {
                    btnCancel.style.display = "none";
                    btnOk.style.display = "none";
                    strParam = txtRPartNumberID.value + ',' + Itemcode[2];
                    SearchList.fn_GetItemStock(strParam, fnReturnItemStock);
                }
            }
        }
        // -- New Part Number Related Ctrl -- //  
    }
    
    if(SelIndex==2)
    {

        var UOMScale= new Array();
        var strtxt=txtRTransUOM.value;
        UOMScale = strtxt.split(",");
        if(UOMScale.length>1)
        {
            txtRTransUOMID1.value=txtRTransUOMID.value;
            txtRTransUOM.value = UOMScale[0]; 
            txtRUOMScale.value = UOMScale[1];
            txtRQty.value=custRound(txtRQty.value,txtRUOMScale.value);
        }

        if(trimAll(txtRBaseUOMID.value) != trimAll(txtRTransUOMID.value))
        if(trimAll(txtRSPGravity.value)=="0")
        {
            alert("This Item does not have Specify Gravity.\n Enter Specify Gravity in Item Master \n");
            return false;
        }
        
        if(trimAll(txtRTransUOMID.value)=="" || trimAll(txtRTransUOMID.value)=="0")
                    alert("Enter Valid UOM");
        else
        {
            fnUomConversion(txtRBaseUOMID.value, txtRTransUOMID.value,txtRQty.value,0,txtRSPGravity.value,txtRBaseUOMName.value, txtRTransUOM.value,0,0,0,1,0,fnRMConUOMDataresult);
        }
        
    }
}

function fnRMGridChange(flag)
{
    fnRMGridElements();
    var strerrmsg="";
    
    if(flag==1)
    {
        if(trimAll(txtRQty.value)=="") 
            txtRQty.value="0";
        if(trimAll(txtRQty.value)==0) 
            strerrmsg+="Qty must be greater than zero\n";  
        else if(parseFloat(txtRQty.value)!=0)
            txtRQty.value=custRound(txtRQty.value,txtRUOMScale.value);


        if(fnIsValidNumber(txtRQty.value)==false)
        {
            txtRQty.value="";
        }   

        if(strerrmsg!="")
        {
            alert("Enter Valid Data for.\n" +strerrmsg);
            fnreplacezero(txtRQty);
            return false;
        }
        
        if(trimAll(strerrmsg)=="")
        {
            if(trimAll(txtRBaseUOMID.value) != trimAll(txtRTransUOMID.value))
            if(trimAll(txtRSPGravity.value)=="0")
            {
                alert("This Item does not have Specify Gravity.\n Enter Specify Gravity in Item Master \n");
                return false;
            }
            
            if(trimAll(txtRTransUOMID.value)=="" || trimAll(txtRTransUOMID.value)=="0")
                    alert("Enter Valid UOM");
            else
            {
                fnUomConversion(txtRBaseUOMID.value, txtRTransUOMID.value,txtRQty.value,0,txtRSPGravity.value,txtRBaseUOMName.value, txtRTransUOM.value,0,0,0,1,0,fnRMConUOMDataresult);
            }
            
            return true;
        }
    }
}


function fnRMConUOMDataresult(result)
{
    fnRMGridElements();
    var stritemdet = result;
    var stritems = stritemdet.split("^");
   
   if(result!="")
   {
        if (stritems.length !=0)
        {

                if(trimAll(txtRTransUOMID.value)!="")
                {
                    txtRTransQty.value = stritems[0];
                }
                else
                {
                    alert("Select Uom");
                    txtRTransUOM.value="";
                }
       }   
   }
   else
   {
        txtRTransUOM.value="";
        txtRTransUOMID.value="";
        txtRTransQty.value="";
   }
 
}


function fnRMGetItemData(strResult)
{
    
    var strArr = strResult.split("^");

    txtRItem.value = strArr[0];
    txtRTransUOM.value = strArr[2];
    txtRTransUOMID.value = strArr[3];
    txtRTransUOMID1.value = strArr[3];
    txtRBaseUOMName.value = strArr[2];
    txtRBaseUOMID.value = strArr[3];
    txtRUOMScale.value = strArr[4];
    txtRSPGravity.value = strArr[5];
    
}

function fnRMGridValidate()
{
    
    fnRMGridElements();
    fnElements();
    fnGridBtnCtrl(false, RpageCtrlStr);
    
    var strerrmsg="";
    
    if(txtRStageNameID.value=="")
        strerrmsg+="Stage\n";
    
    if(trimAll(txtRPartNumber.value)=="")
        strerrmsg+="Part Number\n";
        
    if(trimAll(txtRQty.value)=="")
        strerrmsg+="Quantity\n";
    
      
    

    if(txtRTransUOMID.value =="")
    {
    //        strerrmsg+="UOM\n";
    }
    else
    {
        if(trimAll(txtRBaseUOMID.value) != trimAll(txtRTransUOMID.value))
        {
            if(trimAll(txtRSPGravity.value)=="0" || trimAll(txtRSPGravity.value)=="")
                strerrmsg+="This Item does not have Specify Gravity.\n Enter Specify Gravity in Item Master \n";
                
            if((trimAll(txtRBaseUOMID.value)!="1" && trimAll(txtRBaseUOMID.value)!="2") || (txtRTransUOMID.value !="1" && txtRTransUOMID.value !="2"))
                    strerrmsg+="Conversion Formula between  '"+ txtRBaseUOMName.value + "'  and  '" + txtRTransUOM.value + "'  is not defined.Call IDEATEC for Assistance."
        }
    }
    
    if(trimAll(txtRItemID.value)!="")
    {   
        var ItemID = 0;
        if(cboAgainst.value == 1)
            ItemID = cboBaseItems.value;
        else
        {
            var strSplit = cboBaseItems.value.split('^');
            if(strSplit.length>0)
                ItemID = strSplit[0];
        }
        
        if(trimAll(txtRPartNumberID.value)==ItemID)
            strerrmsg+="Choose different Part Number in Raw Material Grid\n";
    }
 
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        fnGridBtnCtrl(true, RpageCtrlStr);
        return false;
    }
    
    return true;
}


function fnRMChange(flag)
{
     fnRMGridElements();
     
     if(flag =="2")
     {   
        txtRTransQty.value = txtRQty.value;
     }
}

function fnRMValidateStage()
{
    
    fnRMGridElements();
    fnElements();
    
    if(cboBaseItems.value==-1)
    {
        alert('Select BaseItem');
        return false;
    }
    else
    {
        txt_Param = document.getElementById(RPageGridCtrl + "txt_RStageName_webfnparam");
        txt_Param.value = ",'" + hidSessionId.value + "'";
        return true;
    }
        
}

function fnRMStageSelectItem()
{
    
    fnRMGridElements();
    fnElements();
    
    var strData = txtRStageName.value.split(",");
    if (strData.length > 1) {
        txtRStageName.value = strData[0];
        txtRStageCode.value = strData[1];
        txtRStageID.value = txtRStageNameID.value;

        if (cboAgainst.value == 1)
            txtSPBaseItemID.value = cboBaseItems.value;
        else {
            var strSplit = cboBaseItems.value.split("^");
            txtSPBaseItemID.value = strSplit[0];
            txtSPRefDetailID.value = strSplit[1];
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

    fnRMGridElements();
    fnElements();
    if (flagIndex == 0) 
    {
        strParam = fnconcat("ItemID", OleDbTypeInteger, hidOLDItemID.value, 0);
        fnCallWS("JobCardService", strParam, "GetItemData", fnRMGetItemData)   
    }
    else if (flagIndex == 1) 
    {
        txtRPartNumberID.value = hidNewItemID.value;
        txtRPartNumber.value = hidNewPartNumber.value;
        txtRItemID.value = hidNewItemID.value;
        //strParam = fnconcat("ItemID", OleDbTypeInteger, hidNewItemID.value, 0);
        fnCallWS("SearchList", hidNewItemID.value, "fnGetPartno", fndirectresultNew)
        
    }
    
    pnlPartNumber.style.display = "none";
    hidNewItemID.value = "";
    hidNewPartNumber.value = "";
    hidOLDItemID.value = "";
    hidOLDPartNumber.value = "";
}
// -- New Part Number Related Ctrl -- //

function fndirectresultNew(result) {

    fnRMGridElements();
    lblItemStock.innerText = "";
    var stritemdet = result;
    var stritems = stritemdet.split("^");
    if (stritems.length != 0) {
        txtRPartNumber.value = stritems[1];
        txtRPartNumberID.value = stritems[0];
        fnRMSelectItem(1);
        //fnSelectItem(1);
    }
}

