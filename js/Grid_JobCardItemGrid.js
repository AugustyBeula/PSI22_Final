var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlBasestr=masterctrl +"_" + contentholder+"_";
var ctrlstr=masterctrl +"_" + contentholder+"_" + "grdItemsGrid" +"_";
var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "grdItemsGrid"+ "_"+"SECONDLEVEL" +"_";
var PageGridCtrl=masterctrl +"_" + contentholder+"_" + "grdItemsGrid"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_";

var txtGridRefNo;
var txtGridRefID;
var txtGridRefID1;
var txtPartNumber;
var txtPartNumberID;
var txtItemID;
var txtUOM;
var txtItemID;
var txtItem;
var txtDeliveryDate;
var txtQty;
var txtTransUOMID1;
var txtTransUOMID;
var txtBaseUOMName;
var txtBaseUOMID;
var txtTransQty;
var txtUOMScale;
var txtSPGravity;
var txt_DesignNo;
var txt_DesignID;
var txt_DesignID1;
var txt_ICustomerID;
var txtIRefDetailId;
var txt_IDesign_SPGravity;


var txt_Spec;

var txtIRefNoActual;
var txtIJobTypeID;
//var txt_BatchNo;
var txt_SerialNoType;
var txtDate;
 var GridPartNoPopupBtn;
 var txt_IDelFlg;
var txtItem_id;

function fnGridElements()
{
    txtGridRefNo = document.getElementById(PageGridCtrl + "txt_IRefNo_txtsearch");
    txtGridRefID = document.getElementById(PageGridCtrl + "txt_IRefNo_id");
    txtGridRefID1 = document.getElementById(PageGridCtrl + "txt_IRefID");
    txtIRefDetailId = document.getElementById(PageGridCtrl + "txt_IRefDetailId");
    txt_IDelFlg = document.getElementById(PageGridCtrl + "txt_IDelFlg");
    
    txtIRefNoActual = document.getElementById(PageGridCtrl + "txt_IRefNoActual");
    txtIJobTypeID = document.getElementById(PageGridCtrl + "txt_IJobTypeID");
    
    txt_ICustomerID = document.getElementById(PageGridCtrl + "txt_ICustomerID");

    txtPartNumber = document.getElementById(PageGridCtrl + "txt_IPartNumber_txtsearch");
    txtPartNumberID = document.getElementById(PageGridCtrl + "txt_IPartNumber_id");
    GridPartNoPopupBtn = document.getElementById(PageGridCtrl + "btn_Item");

    txtItemID = document.getElementById(PageGridCtrl + "txt_IItemid");
    txtItem = document.getElementById(PageGridCtrl + "txt_IItem_txtsearch");
    txtItem_id = document.getElementById(PageGridCtrl + "txt_IItem_id");
    txtTransUOM = document.getElementById(PageGridCtrl + "txt_ITransUOM_txtsearch");
    txtTransUOMID = document.getElementById(PageGridCtrl + "txt_ITransUOM_id");
    txtTransUOMID1 = document.getElementById(PageGridCtrl + "txt_ITransUomID");
    txtQty = document.getElementById(PageGridCtrl + "txt_IQty");
    txtBaseUOMName = document.getElementById(PageGridCtrl + "txt_IBaseUomName");
    txtBaseUOMID = document.getElementById(PageGridCtrl + "txt_IBaseUomID");
    txtTransQty = document.getElementById(PageGridCtrl + "txt_ITransQty");
    txtUOMScale = document.getElementById(PageGridCtrl + "txt_IUOMScale");
    txtSPGravity = document.getElementById(PageGridCtrl + "txt_ISPGravity");
    
    txt_DesignNo = document.getElementById(PageGridCtrl + "txt_IDesignNo_txtsearch");
    txt_DesignID = document.getElementById(PageGridCtrl + "txt_IDesignNo_id");
    txt_DesignID1 = document.getElementById(PageGridCtrl + "txt_IDesignID");
    txt_IDesign_SPGravity = document.getElementById(PageGridCtrl + "txt_IDesign_SPGravity");
    txt_Spec = document.getElementById(PageGridCtrl + "txt_Spec");
    
    //txt_BatchNo = document.getElementById(PageGridCtrl + "txt_BatchNo");
    txt_SerialNoType=document.getElementById(PageGridCtrl + "txt_SerialNoType");
    txtDate=document.getElementById(ctrlBasestr+"txtDate");
    

  
}

function fnValidateRefNO_Grid()
{
   
    fnGridElements();
    fnElements();
        
    if(hidJobcardVsCustomer.value.toUpperCase() == "ONE" && txtCustomerID.value == "")
    {
        //alert("Enter Valid Data For Customer.");
        //return false;
    }
    
    var JobTypeID = 0;
    if(hidJobcardJobType.value.toUpperCase()=="REQUIRED")
    {
        if(cboJobType.value == "-1")
        {
            alert("Enter valid Job Type");
            return false;
        }
        else
            JobTypeID = cboJobType.value;
    }
    
    txt_Param=document.getElementById(PageGridCtrl + "txt_IRefNo_webfnparam");
    
    if (txtCustomerID.value=="")
        txt_Param.value=",'" + txtDate.value + "',0," + cboAgainst.value + "," + JobTypeID;
    else
        txt_Param.value=",'" + txtDate.value + "',"+ txtCustomerID.value + "," + cboAgainst.value + "," + JobTypeID;
}

function fnValidatePartNumber(selIndex)
{
    
    fnGridElements();
    fnElements();
    var strAgainst = cboAgainst.value;
    var JobTypeID = 0;
    if(selIndex ==1)
    {
   if(hidJobcardJobType.value.toUpperCase()=="REQUIRED")
    {
        if(cboJobType.value == "-1")
        {
            alert("Enter valid Job Type");
            return false;
        }
        else
            JobTypeID = cboJobType.value;
    }
    
    if(strAgainst == "2" || strAgainst == "3" || strAgainst == "4")
    {
        if(txtGridRefNo.value=="0" || txtGridRefNo.value=="")
        {
            alert("Enter Valid Data For RefNo.");
            return false;
        }
        
    }
    
    txt_IParam = document.getElementById(PageGridCtrl + "txt_IPartNumber_webfnparam");
    if(txtCustomerID.value=="")
        txt_IParam.value = ",'" + txtGridRefNo.value + "',0,'" + strAgainst + "'," + JobTypeID + ",0" + "," + hidRefnoPrefix.value + "," + txtGridRefID1.value;
    else
        txt_IParam.value = ",'" + txtGridRefNo.value + "'," + txtCustomerID.value + ",'" + strAgainst + "'," + JobTypeID + ",0" + "," + hidRefnoPrefix.value + "," + txtGridRefID1.value;
    
    return true;
    } 
    if(selIndex == 2)
    {
    if(hidJobcardJobType.value.toUpperCase()=="REQUIRED")
    {
        if(cboJobType.value == "-1")
        {
            alert("Enter valid Job Type");
            return false;
        }
        else
            JobTypeID = cboJobType.value;
    }
    
    if(strAgainst == "2" || strAgainst == "3" || strAgainst == "4")
    {
        if(txtGridRefNo.value=="0" || txtGridRefNo.value=="")
        {
            alert("Enter Valid Data For RefNo.");
            return false;
        }
        
    }
    
    txt_IParam = document.getElementById(PageGridCtrl + "txt_IItem_webfnparam");
    if(txtCustomerID.value=="")
        txt_IParam.value = ",'" + txtGridRefNo.value + "',0,'" + strAgainst + "'," + JobTypeID + ",0" + "," + hidRefnoPrefix.value + "," + txtGridRefID1.value;
    else
        txt_IParam.value = ",'" + txtGridRefNo.value + "'," + txtCustomerID.value + ",'" + strAgainst + "'," + JobTypeID + ",0" + "," + hidRefnoPrefix.value + "," + txtGridRefID1.value;
    
    return true;
    }
}

function fnValidateDesignNo()
{
    fnGridElements();
    fnElements();
    
    var strAgainst = cboAgainst.value;
    

    if(txtPartNumberID.value=="0" || txtPartNumberID.value=="")
    {
        alert("Enter Valid Data For Part Number.");
        return false;
    }
    
    txt_IParam = document.getElementById(PageGridCtrl + "txt_IDesignNo_webfnparam");

    txt_IParam.value = "," + txtPartNumberID.value + "," + txtTransUOMID.value;
    
    return true; 
}

function fnSelectItem(SelIndex)
{
    
     fnGridElements();
    fnElements();    
    if(SelIndex==1)
    {
        var strSplit = txtGridRefID.value.split(",");
    
        if(strSplit.length > 1)
        {
            txtGridRefID1.value = strSplit[0];
            txt_ICustomerID.value = strSplit[2];
            hidRefnoPrefix.value=strSplit[5];
                         
            if(hidJobcardVsCustomer.value.toUpperCase() == "ONE" && txtCustomerID.value == "")
            {
                txtCustomer.value = strSplit[1];
                txtCustomerID.value = strSplit[2];
                hidCustomer.value = strSplit[1];
                hidCustomerID.value = strSplit[2];
            }
            
            var strRefNoActual= strSplit[3].split("/");
            txtIRefNoActual.value = strRefNoActual[0];
            txtIJobTypeID.value = strSplit[4];
        }
        txtPartNumber.value="";
        txtPartNumberID.value ="";
        txtItemID.value="";
        txtItem.value="";
        txtQty.value="";
        txtTransUOM.value="";
        txtTransUOMID.value="";
        txtBaseUOMName.value ="";
        txtBaseUOMID.value = "";
        txt_DesignNo.value = "";
        txt_DesignID.value = "";
        txt_DesignID1.value = "";
    }
    
     if(SelIndex==2)
    {
        var strData = txtPartNumber.value.split(",");
        if (strData.length > 1) {
            txtPartNumber.value = strData[0];
            txtItem.value = strData[1];


            var strParam = "";

            if (cboAgainst.value == "2" || cboAgainst.value == "3" || cboAgainst.value == "4") {
                var strDataID = txtPartNumberID.value.split(",");
                if (strDataID.length > 1) {
                    txtPartNumberID.value = strDataID[0];
                    txtIRefDetailId.value = strDataID[1];

                    txtItem_id.value = txtPartNumberID.value;
                    txtItemID.value = txtPartNumberID.value;

                    if (trimAll(txtPartNumber.value) != "") {
                        var btn_Item = document.getElementById(PageGridCtrl + "btn_Item");
                        btn_Item.innerText = "i";
                    }

                    strParam = fnconcat("RefID", OleDbTypeInteger, txtIRefDetailId.value, 1);
                    strParam += fnconcat("RefType", OleDbTypeTinyInt, cboAgainst.value, 1);
                    strParam += fnconcat("JobTypeID", OleDbTypeInteger, cboJobType.value, 1);
                    strParam += fnconcat("Date", OleDbTypeInteger, txtDate.value, 0);
                    fnCallWS("JobCardService", strParam, "GetRefItemData", fnGetRefItemData)
                }
            }
            else {
                txtItem_id.value = txtPartNumberID.value;
                txtItemID.value = txtPartNumberID.value;

                strParam = fnconcat("ItemID", OleDbTypeInteger, txtPartNumberID.value, 0);
                fnCallWS("JobCardService", strParam, "GetItemData", fnGetItemData);
            }
        }
         
        
    }
    
    if(SelIndex==3)
    {

        var UOMScale= new Array();
        var strtxt=txtTransUOM.value;
        UOMScale = strtxt.split(",");
        if(UOMScale.length>1)
        {
//            txt_DesignNo.value = ""; 
//            txt_DesignID.value = "";
//            txt_DesignID1.value = ""; 
    
            txtTransUOMID1.value=txtTransUOMID.value;
            txtTransUOM.value = UOMScale[0]; 
            txtUOMScale.value = UOMScale[1];
            txtQty.value=custRound(txtQty.value,txtUOMScale.value);
        }

        if(trimAll(txtBaseUOMID.value) != trimAll(txtTransUOMID.value))
        if(trimAll(txtSPGravity.value)=="0")
        {
            alert("This Item does not have Specify Gravity.\n Enter Specify Gravity in Item Master \n");
            return false;
        }
        
        if(trimAll(txtTransUOMID.value)=="" || trimAll(txtTransUOMID.value)=="0")
                    alert("Enter Valid UOM");
        else
        {
            fnUomConversion(txtBaseUOMID.value,txtTransUOMID.value,txtQty.value,0,txtSPGravity.value,txtBaseUOMName.value, txtTransUOM.value,0,0,0,1,0,fnComConUOMDataresult);
        }
        
    }
    
    if(SelIndex==4)
    {
        if(txt_DesignID.value!="")
        {
            var strSplit = txt_DesignID.value.split(',');
            if (strSplit.length > 1) {
                txt_DesignID1.value = strSplit[0];
            txt_IDesign_SPGravity.value = strSplit[1];
        } 
        }
        else
        {
            txt_DesignID1.value = "";
            txt_IDesign_SPGravity.value = "";
            txt_DesignNo.value = "";
                    
        }
        
    }
    if(SelIndex==5)
    {
        var strData = txtItem.value.split(",");
        if (strData.length > 1) {
            txtItem.value = strData[0];
            txtPartNumber.value = strData[1];


            var strParam = "";

            if (cboAgainst.value == "2" || cboAgainst.value == "3" || cboAgainst.value == "4") {
                var strDataID = txtItem_id.value.split(",");
                txtPartNumberID.value = strDataID[0];
                txtIRefDetailId.value = strDataID[1];
                txtItem_id.value = txtPartNumberID.value;
                txtItemID.value = txtPartNumberID.value;

                if (trimAll(txtItem.value) != "") {
                    var btn_Item = document.getElementById(PageGridCtrl + "btn_Item");
                    btn_Item.innerText = "i";
                }

                strParam = fnconcat("RefID", OleDbTypeInteger, txtIRefDetailId.value, 1);
                strParam += fnconcat("RefType", OleDbTypeTinyInt, cboAgainst.value, 1);
                strParam += fnconcat("JobTypeID", OleDbTypeInteger, cboJobType.value, 1);
                strParam += fnconcat("Date", OleDbTypeInteger, txtDate.value, 0);
                fnCallWS("JobCardService", strParam, "GetRefItemData", fnGetRefItemData)
            }
            else {
                var strDataID = txtItem_id.value.split(",");
                txtPartNumberID.value = strDataID[0];
                txtIRefDetailId.value = strDataID[1];

                txtItem_id.value = txtPartNumberID.value;
                txtItemID.value = txtPartNumberID.value;

                strParam = fnconcat("ItemID", OleDbTypeInteger, txtPartNumberID.value, 0);
                fnCallWS("JobCardService", strParam, "GetItemData", fnGetItemData);
            }

        }
    }
}


function fnValidateUOM()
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
        var txt_Param=document.getElementById(PageGridCtrl+"txt_ITransUOM_webfnparam");
        txt_Param.value=",'" + txtPartNumberID.value + "'"
        return true;
    }
}


function fnItemsGridChange(flag)
{
    fnGridElements();
    var strerrmsg="";
    
    if(flag==1)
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
        }   

        if(strerrmsg!="")
        {
            alert("Enter Valid Data for.\n" +strerrmsg);
            fnreplacezero(txtQty);
            return false;
        }
        
        if(trimAll(strerrmsg)=="")
        {
            
            if(trimAll(txtBaseUOMID.value) != trimAll(txtTransUOMID.value))
            if(trimAll(txtSPGravity.value)=="0")
            {
                alert("This Item does not have Specify Gravity.\n Enter Specify Gravity in Item Master \n");
                return false;
            }
            
            if(trimAll(txtTransUOMID.value)=="" || trimAll(txtTransUOMID.value)=="0")
                    alert("Enter Valid UOM");
            else
            {
                fnUomConversion(txtBaseUOMID.value,txtTransUOMID.value,txtQty.value,0,txtSPGravity.value,txtBaseUOMName.value, txtTransUOM.value,0,0,0,1,0,fnComConUOMDataresult);
            }
            
            return true;
        }
    }
}


function fnComConUOMDataresult(result)
{
    fnGridElements();
    var stritemdet = result;
    var stritems = stritemdet.split("^");
   
   if(result!="")
   {
        if (stritems.length !=0)
        {

                if(trimAll(txtTransUOMID.value)!="")
                {
                    txtTransQty.value = stritems[0];
                }
                else
                {
                    alert("Select Uom");
                    txtTransUOM.value="";
                }
       }   
   }
   else
   {
        txtTransUOM.value="";
        txtTransUOMID.value="";
        txtTransQty.value="";
   }
 
}


function fnGetItemData(strResult)
{
    
    var strArr = strResult.split("^");

    txtItem.value = strArr[0];
    txtTransUOM.value = strArr[2];
    txtTransUOMID.value = strArr[3];
    txtTransUOMID1.value = strArr[3];
    txtBaseUOMName.value = strArr[2];
    txtBaseUOMID.value = strArr[3];
    txtUOMScale.value = strArr[4];
    txtSPGravity.value = strArr[5];
    
    txt_DesignNo.value = strArr[6];
    txt_DesignID.value = strArr[7];
    txt_DesignID1.value = strArr[7];
    txt_IDesign_SPGravity.value = strArr[8];
    txt_SerialNoType.value = strArr[9];
    
    
    if(cboAgainst.value == "1")
        txt_Spec.disabled = false;
    else
        txt_Spec.disabled = true;
    
}

function fnGetRefItemData(strResult)
{
    
    fnElements();

    var strArr = strResult.split("^"); 

    txtTransUOM.value = strArr[0];
    txtTransUOMID.value = strArr[1];
    txtTransUOMID1.value = strArr[1];
    txtUOMScale.value = strArr[2];
    txtBaseUOMName.value = strArr[3];
    txtBaseUOMID.value = strArr[4];
    txtQty.value = strArr[5];
    txtTransQty.value = strArr[6];
    txtSPGravity.value = strArr[7];
    txt_Spec.value = strArr[11];
    
    txt_DesignNo.value = strArr[8];
    txt_DesignID.value = strArr[9];
    txt_DesignID1.value = strArr[9];
    txt_IDesign_SPGravity.value = strArr[10];
    
    txt_SerialNoType.value=strArr[12];
    txt_IDelFlg.value = "0";
    
//    
//    var snoPrefix = ""
//    if(cboAgainst.value =="2")
//        snoPrefix = "S";
//    else if(cboAgainst.value =="3")
//        snoPrefix = "W";
//    else if(cboAgainst.value =="3")
//        snoPrefix = "J";
//        
//    var snoYear = strArr[13];

//    
//    if(txt_SerialNoType.value =="3")
//    {
//        txt_BatchNo.value= snoPrefix + snoYear + '-' + txtGridRefID1.value;
//    }
    
    txtTransUOM.disabled=true;
    txt_Spec.focus;
//    txtTransUOMID.disabled=true;
    
}

function fnGridValidate()
{
    
    fnGridElements();
    fnElements();
    fnGridBtnCtrl(false, ctrlstrItemsgrid);
    
    var strerrmsg="";
    
    if(trimAll(txtPartNumber.value)=="" || txtPartNumberID.value =="0" || txtPartNumberID.value =="")
        strerrmsg+="Part Number\n";
       
    if(trimAll(txtItem.value)=="" || txtItem_id.value =="0" || txtItem_id.value =="")
        strerrmsg+="Item Name\n";
        
    if(trimAll(txtQty.value)=="")
        strerrmsg+="Quantity\n";
        
    if(txt_ICustomerID.value == "")
        txt_ICustomerID.value = "0"

    if (txtGridRefNo.value == "")
        txtGridRefNo.value = 0

    if (txtGridRefID.value == "")
        txtGridRefID.value = 0

    if (txtIRefDetailId.value == "")
        txtIRefDetailId.value = 0

    if (txtGridRefID1.value == "")
        txtGridRefID1.value = 0

    if (txtIJobTypeID.value == "")
        txtIJobTypeID.value = 0

    if (txtIRefNoActual.value == "")
        txtIRefNoActual.value = 0

    if(txtTransUOMID.value =="")
        strerrmsg+="UOM\n";
    else
    {    
        if(trimAll(txtBaseUOMID.value) != trimAll(txtTransUOMID.value))
        {
            if(trimAll(txtSPGravity.value)=="0" || trimAll(txtSPGravity.value)=="")
                strerrmsg+="This Item does not have Specify Gravity.\n Enter Specify Gravity in Item Master \n";
                
            if((trimAll(txtBaseUOMID.value)!="1" && trimAll(txtBaseUOMID.value)!="2") || (txtTransUOMID.value !="1" && txtTransUOMID.value !="2"))
                strerrmsg+="Conversion Formula between  '"+ txtBaseUOMName.value + "'  and  '" + txtTransUOM.value + "'  is not defined.Call IDEATEC for Assistance."
        }
    }       
        
    if(txt_DesignID1.value == "")
    {
        txt_DesignID1.value = "0"
        txt_IDesign_SPGravity.value = "0"
    }
    
    if (txt_DesignNo.value !="")
    {    
        if(txt_DesignID1.value == "" || txt_DesignID1.value == "0")
        {
            strerrmsg+="Design No \n";
        }
    }
    
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        fnGridBtnCtrl(true, ctrlstrItemsgrid);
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
}


function fnChange()
{

}

function fnOpenPopUp()
{
    fnElements();
    fnGridElements();
    
    txt_Date=document.getElementById(pageCtrlBaseStr+"txtDate");
    //hidcustomerid=document.getElementById(pageCtrlBaseStr+"hidcustomerid");
    
//    if(trimAll(hidcustomerid.value)=="")
//    {
//        alert("Enter Customer Name");
//        return false;
//    }

    if(hidJobcardJobType.value.toUpperCase()=="REQUIRED")
    {
        if(cboJobType.value == "-1")
        {
            alert("Choose Job Type");
            return false;
        }
    }
    
    if(trimAll(txt_Date.value)=="")
    {
        alert("Enter Valid Job Date");
        return false;
    }

    //if(trimAll(txtPartNumberID.value)=="" && cboAgainst.value == "1")
    //    if(cboProperty.value=="-1")
    //    {
    //        alert("Choose Property Group");
    //        return false;
    //    }
    
    if(cboAgainst.value == "1")
    {
        //if(trimAll(txtPartNumberID.value)=="")
        //{
        //    window.open("../Sales/GN_ItemSearch_CreationPopup.aspx?PropertyID="+cboProperty.options[cboProperty.selectedIndex].text + "&strDate="+txtDate.value +"&strCustomer=0");
        //}
        //else
        //{
        if (trimAll(txtPartNumberID.value) == "") {
            alert("Enter PartNumber");
            return false;
        }
            window.open("../Masters/Item.aspx?id="+txtPartNumberID.value + "&PopID=1");
        //}
    }
    else
    {
        if(trimAll(txtPartNumberID.value)=="")
        {
            alert("Enter PartNumber");
            return false;
        }
        window.open("../Masters/Item.aspx?id="+txtPartNumberID.value + "&PopID=1");
    }
    
}