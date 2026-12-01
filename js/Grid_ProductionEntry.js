// JScript File
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
var GridCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
var PageGridCtrl=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_";


var txtBarCode;
var txtJobNo;
var txtJobID;
var txtPartNumber;
var txtItem;
var txtItem_id;
var txtItemId;
var txtStage;
//var txtStageId;
var txtQty;
var txtuom;
var txtJobDetID;
var txtHidStageID;
var txtHidJobID;
var txt_Spec;
var txt_PEntryDetailID;
var txt_uomID;
var txt_BaseUOMID;
var txt_TransQty;
var txt_UOMScale;
var txt_SPGravity;
var txt_BaseUOM;
var txt_JobStatus;
var txt_JobDate;

function fnGetGridElements()
{
    txtBarCode=document.getElementById(PageGridCtrl+"txt_Barcode");
    txtJobNo=document.getElementById(PageGridCtrl+"txt_JobNo_txtsearch");
    txtJobID=document.getElementById(PageGridCtrl+"txt_JobNo_id");
    txtHidJobID=document.getElementById(PageGridCtrl+"txt_JobID");
    txtPartNumber=document.getElementById(PageGridCtrl+"txt_PartNumber_txtsearch");
    txtPartNumber_id=document.getElementById(PageGridCtrl+"txt_PartNumber_id");
    txtItem=document.getElementById(PageGridCtrl+"txt_Item_txtsearch");
    txtItem_id=document.getElementById(PageGridCtrl+"txt_Item_id");
    txtItemId = document.getElementById(PageGridCtrl + "txt_Itemid");
    txtJobDetID=document.getElementById(PageGridCtrl+"txt_JobDetID");
    txt_Spec=document.getElementById(PageGridCtrl+"txt_Spec");
    txtStage=document.getElementById(PageGridCtrl+"txt_Stage");
    //txtStageId=document.getElementById(PageGridCtrl+"txt_Stage_id");
    txtHidStageID=document.getElementById(PageGridCtrl+"txt_StageID");
    txtQty=document.getElementById(PageGridCtrl+"txt_Qty");
    txtuom=document.getElementById(PageGridCtrl+"txt_uom");
    txt_PEntryDetailID=document.getElementById(PageGridCtrl+"txt_PEntryDetailID");
    txt_uomID=document.getElementById(PageGridCtrl+"txt_uomID");               
    txt_BaseUOMID=document.getElementById(PageGridCtrl+"txt_BaseUOMID");                         
    txt_TransQty=document.getElementById(PageGridCtrl+"txt_TransQty");
    txt_UOMScale=document.getElementById(PageGridCtrl+"txt_UOMScale");
    txt_SPGravity=document.getElementById(PageGridCtrl+"txt_SPGravity");
    txt_BaseUOM=document.getElementById(PageGridCtrl+"txt_BaseUOM");
    txt_JobStatus=document.getElementById(PageGridCtrl+"txt_JobStatus");
    txt_JobDate=document.getElementById(PageGridCtrl+"txt_JobDate");
}

function fnGridValidate()
{
    fnGetGridElements();
    fnGridBtnCtrl(false, pageCtrlStr);
    var strerrmsg="";
    
    if(trimAll(txtBarCode.value)=="" || trimAll(txtBarCode.value)=="0" )
    {
        strerrmsg = "Barcode\n";
    }
    
    if(trimAll(txtJobNo.value)=="")
    {
        strerrmsg = "JobNo\n";
    }
    
    if(trimAll(txtPartNumber.value)=="")
    {
        strerrmsg += "PartNumber\n";
    }
    if(trimAll(txtItem.value)=="")
    {
        strerrmsg += "Item Name\n";
    }
    
    if(trimAll(txtStage.value)=="")
    {
        strerrmsg += "Stage\n";
    }
    
    if(trimAll(txtQty.value)=="")
    {
        strerrmsg += "Qty\n";
    }
    
    if(trimAll(txt_uomID.value)=="")
    {
        strerrmsg += "UOM\n";
    }
    
    if(strerrmsg!="")
    {
        alert("Enter Valid data for.\n"+strerrmsg);
        fnGridBtnCtrl(true, pageCtrlStr);
        return false;  
    }
}

function fnFormatGrid()
{
        var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
        var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
        var gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
        if(gv_ID!=null)
        {
            if(trimAll(hid_GridFormat.value)!="")
            {
                var strData=hid_GridFormat.value  
                fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
            }
        }
        var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
        if(hidActiveCtrlColorReQ.value=="1")
        fn_SetCtrlColors();
        fnload(1);
}

function fnSelectItem(flag)
{
    
    fnGetGridElements();
     
     if(flag==1)
     {
         if(trimAll(txtJobID.value)=="" || trimAll(txtJobID.value)=="0")
         {
            alert('Enter JobNo');
            return false;
         }
         
         var ItemCode = new Array();
         var strText = txtPartNumber.value;
         var strParam="";
         
         var BarCode = new Array();
         var strBCode=txtPartNumber_id.value;
         BarCode = strBCode.split("&");
         if (BarCode.length > 1) {
             txtPartNumber_id.value = BarCode[0];
             txtBarCode.value = BarCode[1];

             var JobDet = new Array();
             JobDet = txtBarCode.value.split("/");
             ItemCode = strText.split(",");

             txtPartNumber.value = ItemCode[0];
             strParam = fnconcat("ItemCode", OleDbTypeVarChar, txtPartNumber.value, 1);
             strParam += fnconcat("JobDetailID", OleDbTypeInteger, JobDet[0], 1);
             strParam += fnconcat("StageID", OleDbTypeInteger, JobDet[1], 0);
             fnCallWS("ProductionEntryService", strParam, "fn_GetItemData", "fn_RetItemDet")
         }
     }
     
     if(flag==2)
     {
//        var JobDet = new Array();
//        var strJob;
//        
//        strJob = txtJobID.value;
//        JobDet=strJob.split("&");
//        txtJobID.value=JobDet[0];
//        txtBarCode.value=JobDet[1];
        // txtHidJobID.value=txtJobID.value;
        //txtHidStageID.value=txtStageId.value;  
        var JobStatus = new Array();
        var strText = txtJobID.value;
        JobStatus = strText.split("/");
        if (JobStatus.length > 1) {
            txtJobID.value = JobStatus[0];
            txt_JobStatus.value = JobStatus[1];
            txtHidJobID.value = txtJobID.value;
            txt_JobDate.value = JobStatus[2];
            fnGetSinglePartnumber();
        }
        
     } 
     
     if(flag==3)
     {
        txtHidJobID.value=txtJobID.value
     } 
     
     if(flag==4)
     {
        if(trimAll(txtBarCode.value)=="" || trimAll(txtBarCode.value)=="0" )
        {
            alert('Enter Barcode');
            return false;
        }

        var BarCode = new Array();
        var strText = txtBarCode.value;

        var strParam="";

        BarCode = strText.split("/");
        if (BarCode.length > 1) {
            strParam = fnconcat("JobDetailID", OleDbTypeInteger, BarCode[0], 1);
            strParam += fnconcat("StageID", OleDbTypeInteger, BarCode[1], 0);
            fnCallWS("ProductionEntryService", strParam, "fnGetBarCodeDetails", "fn_RetBarCodeDet")
        }
     } 
     if(flag==5)
     {
         if(trimAll(txtJobID.value)=="" || trimAll(txtJobID.value)=="0")
         {
            alert('Enter JobNo');
            return false;
         }
         
         var ItemCode = new Array();
         var strText = txtItem.value;
         var strParam="";
         
         var BarCode = new Array();
         var strBCode=txtItem_id.value;
         BarCode = strBCode.split("&");
         if (BarCode.length > 1) {
             txtItem_id.value = BarCode[0];
             txtBarCode.value = BarCode[1];

             var JobDet = new Array();
             JobDet = txtBarCode.value.split("/");
             ItemCode = strText.split(",");
             txtItem.value = ItemCode[0];
             txtPartNumber.value = ItemCode[1];
             strParam = fnconcat("ItemCode", OleDbTypeVarChar, txtPartNumber.value, 1);
             strParam += fnconcat("JobDetailID", OleDbTypeInteger, JobDet[0], 1);
             strParam += fnconcat("StageID", OleDbTypeInteger, JobDet[1], 0);
             fnCallWS("ProductionEntryService", strParam, "fn_GetItemData", "fn_RetItemDet")
         }
     } 
}

function fn_RetItemDet(result)
{
    
    fnGetGridElements();
    fnElements();
    
    var strItemDet;
    var strItems;
    
    strItemDet=result;
    strItems=strItemDet.split("^");
    
    //txtHidJobID.value=txtBarCode_id.value;
    //txtJobNo.value=strItems[0];
    
    //txtPartNumber.value=strItems[0];
    txtItem.value=strItems[1];
    txtItemId.value=strItems[2];
    txtJobDetID.value=strItems[3];
    txt_Spec.value=strItems[4];
    txtStage.value=strItems[5];
    txtHidStageID.value=strItems[6];
    txtuom.value=strItems[7];
    txt_PEntryDetailID.value=strItems[8];
    txt_uomID.value=strItems[9];
    txt_BaseUOMID.value=strItems[10];
    txt_UOMScale.value=strItems[11];
    txt_SPGravity.value=strItems[12];
    txt_BaseUOM.value=strItems[13];
}

function fn_RetBarCodeDet(result)
{
    fnGetGridElements();
    fnElements();
    
    var strItemDet;
    var strItems;
    
    
    strItemDet=result;
    strItems=strItemDet.split("^");
    
    if(trimAll(strItems[4])=="" || trimAll(strItems[4])==0) 
    {
        alert("Invalid BarCode");
        txtBarCode.focus();
        return false;
    }
    else if(trimAll(strItems[7])=="" || trimAll(strItems[7])==0) 
    {
        alert("Invalid BarCode");
        txtBarCode.focus();
        return false;
    }
    else if(trimAll(strItems[16])==1)
    {
        alert("Job Completed, Production Entry Not allowed");
        txtBarCode.focus();
        return false;
    }
    else if(trimAll(strItems[16])>1)
    {
        alert("Job is Not Open, contact System Administrator");
        txtBarCode.focus();
        return false;
    }
    else 
    {
        if(fnCompareDt(txtDate.value,strItems[17])==2)
        {
            alert("Voucher Date : " + txtDate.value + " should be >= Job Date :" + strItems[17]);
            txtBarCode.focus();
            return false;
        }
    }

    txtJobNo.value=strItems[0];
    txtJobID.value=strItems[10];
    txtHidJobID.value=strItems[10];
    txtPartNumber.value=strItems[1];
    txtPartNumber_id.value=strItems[3];
    txtItem.value=strItems[2];
    txtItemId.value=strItems[3];
    txtJobDetID.value=strItems[4];
    txt_Spec.value=strItems[5];
    txtStage.value=strItems[6];
    txtHidStageID.value=strItems[7];
    txtuom.value=strItems[8];
    txt_PEntryDetailID.value=strItems[9];
    txt_uomID.value=strItems[11];
    txt_BaseUOMID.value=strItems[12];
    txt_UOMScale.value=strItems[13];
    txt_SPGravity.value=strItems[14];
    txt_BaseUOM.value=strItems[15];
    txt_JobStatus.value=strItems[16];
    txt_JobDate.value=strItems[17];
    
}

function fn_RetStageDet(result)
{
    fnGetGridElements();
    fnElements();
    
    var strStageDet;
    var strStages;
    
    strStageDet=result;
    strStages=strStageDet.split("^");
    
}

function fnvalidatepartnumber(flag)
{
    fnElements();
    fnGetGridElements();
   
    if(flag==1)
    {
         if(trimAll(txtJobID.value)=="" || trimAll(txtJobID.value)=="0")
         {
            alert('Enter JobNo');
            return false;
         }
        
        txt_Param = document.getElementById(PageGridCtrl+"txt_PartNumber_webfnparam");
        txt_Param.value="," + txtJobID.value;
        return true;
    } 
    
    if(flag==2)
    {
        var strErrMsg="";
        if(trimAll(txtDate.value)=="")
        {
            strErrMsg = "Voucher Date \n";
        }
        
        if(strErrMsg!="")
        {
            alert("Enter valid data for.\n"+strErrMsg);
            return false;
        }
        
        txt_Param = document.getElementById(PageGridCtrl+"txt_JobNo_webfnparam");
        txt_Param.value=",'" + txtDate.value+"'";
    }  
    if(flag==3)
    {
         if(trimAll(txtJobID.value)=="" || trimAll(txtJobID.value)=="0")
         {
            alert('Enter JobNo');
            return false;
         }
        
        txt_Param = document.getElementById(PageGridCtrl+"txt_Item_webfnparam");
        txt_Param.value="," + txtJobID.value;
        return true;
    }      
}


function fnChange()
{
    var strerrmsg="";
    fnGetGridElements();
    fnElements();
   // hid_spiss=document.getElementById(pageCtrlBaseStr+"hidspiss");

    if(trimAll(txtQty.value)=="") 
    strerrmsg+="Qty\n";  

    if(trimAll(txtQty.value)!="" && trimAll(txtQty.value)==0)
    strerrmsg+="Qty must be greater than zero\n";  
    else if(parseFloat(txtQty.value)!=0)
    txtQty.value=custRound(txtQty.value,txt_UOMScale.value);
    txtQty.focus();

    if(strerrmsg!="")
    {
        fnreplacezero(txtQty);
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
    {
        if(trimAll(txt_BaseUOMID.value)== trimAll(txt_uomID.value))
        {
            txt_TransQty.value=txtQty.value;
        }
        else
        {

            if(trimAll(txt_SPGravity.value)=="0" || trimAll(txt_SPGravity.value)=="")
            {
            alert("This Item does not have Specify Gravity.\n Enter Specify Gravity in Item Master \n");
            return false;
            }

            if(trimAll(txt_uomID.value)=="" || trimAll(txt_uomID.value)=="0")
            alert("Enter Valid UOM");
            else
            {
                fnUomConversion(txt_BaseUOMID.value,txt_uomID.value,txtQty.value,0,txt_SPGravity.value,txt_BaseUOM.value, txtuom.value,txtItemId.value,1,hidPEID.value,1,0,fnComConUOMDataresult);
            }
        }
    }
}


function fnComConUOMDataresult(result)
{
    fnGetGridElements();
    var stritemdet = result;
    var stritems = stritemdet.split("^");

    if(result!="")
    {
        if (stritems.length !=0)
        {
            if(trimAll(txt_uomID.value)!="")
                txt_TransQty.value = stritems[0];
            else
            {
                alert("Select Uom");
                //txt_TransUOM.value="";
            }

        }   
    }
    else
    {
        txt_uomID.value="";
        txt_TransQty.value="";
    }
}

function fnGetSinglePartnumber()
{
    fnGetGridElements();
    ProductionEntryService.GetItemData(txtPartNumber.value,txtHidJobID.value,fnPartnumberSingle)
}

function fnPartnumberSingle(result)
{
    
    var stritemdet = result;
    var stritems = stritemdet.split("~");
    if(stritems.length ==1)
    {
        var strItems1 = stritems[0].split("$");
        //if (strItems1.length > 1) {
        txtPartNumber.value=strItems1[0];
        txtPartNumber_id.value=strItems1[1];

        fnSelectItem(1);
        //}
    }
}


function fnclearCtrl(result) {

    fnGetGridElements();
    if (result == 1) {
        txtBarCode.value = "";
        txtJobNo.value = "";
        txtJobID.value = "";
        txtHidJobID.value = "";
        txtPartNumber.value = "";
        txtPartNumber_id.value = "";
        txtItem.value = "";
        txtItemId.value = "";
        txtJobDetID.value = "";
        txt_Spec.value = "";
        txtStage.value = "";
        txtHidStageID.value = "";
        txtuom.value = "";
        txt_PEntryDetailID.value = "";
        txt_uomID.value = "";
        txt_BaseUOMID.value = "";
        txt_UOMScale.value = "";
        txt_SPGravity.value = "";
        txt_BaseUOM.value = "";
        txt_JobStatus.value = "";
        txt_JobDate.value = "";
    }
    if (result == 2 || result == 3) {
        txtPartNumber.value = "";
        txtPartNumber_id.value = "";
        txtItem.value = "";
        txtItemId.value = "";
        txtJobDetID.value = "";
        txt_Spec.value = "";
        txtStage.value = "";
        txtHidStageID.value = "";
        txtuom.value = "";
        txt_PEntryDetailID.value = "";
        txt_uomID.value = "";
        txt_BaseUOMID.value = "";
        txt_UOMScale.value = "";
        txt_SPGravity.value = "";
        txt_BaseUOM.value = "";
        txt_JobStatus.value = "";
        txt_JobDate.value = "";
    }
}
