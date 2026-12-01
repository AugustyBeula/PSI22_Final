// JScript File
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
var GridCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
var PageGridCtrl=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_";

var txt_Barcode;            
var txt_JobNo;
var txt_JobNo_id;
var txt_JobID;
var txt_PartNumber;
var txt_PartNumber_id;
var txt_Item;
var txt_Item_id;
var txt_Itemid;
var txt_JobDetID;
var txt_Spec;
var txt_Qty;
var txt_uom;
var txt_GRNDetailID;
var txt_uom_id;
var txt_BaseUomName;
var txt_Baseuomid;
var txt_UOMScale;
var txt_transuomid;
var txt_TransQty;
var txt_SPGravity;
var txt_JobStatus;
var txt_JobDate;
var txt_SerialNoType;
var txt_Pack;
var txt_SerialNo;
var txt_RowNo;
var txt_DelFlg;
var gv_ID;

function fnGetGridElements()
{
    txt_Barcode=document.getElementById(PageGridCtrl+"txt_Barcode");    
    txt_JobNo=document.getElementById(PageGridCtrl+"txt_JobNo_txtsearch");
    txt_JobNo_id=document.getElementById(PageGridCtrl+"txt_JobNo_id");
    txt_JobID=document.getElementById(PageGridCtrl+"txt_JobID");
    txt_PartNumber=document.getElementById(PageGridCtrl+"txt_PartNumber_txtsearch");
    txt_PartNumber_id=document.getElementById(PageGridCtrl+"txt_PartNumber_id");
    txt_Item=document.getElementById(PageGridCtrl+"txt_Item_txtsearch");
    txt_Item_id=document.getElementById(PageGridCtrl+"txt_Item_id");
    txt_Itemid=document.getElementById(PageGridCtrl+"txt_Itemid");
    txt_JobDetID=document.getElementById(PageGridCtrl+"txt_JobDetID");
    txt_Spec=document.getElementById(PageGridCtrl+"txt_Spec");
    txt_Qty=document.getElementById(PageGridCtrl+"txt_Qty");
    txt_uom=document.getElementById(PageGridCtrl+"txt_uom_txtsearch");
    txt_uom_id=document.getElementById(PageGridCtrl+"txt_uom_id");
    txt_BaseUomName=document.getElementById(PageGridCtrl+"txt_BaseUomName");
    txt_Baseuomid=document.getElementById(PageGridCtrl+"txt_Baseuomid");
    txt_UOMScale=document.getElementById(PageGridCtrl+"txt_UOMScale");
    txt_transuomid=document.getElementById(PageGridCtrl+"txt_transuomid");
    txt_TransQty=document.getElementById(PageGridCtrl+"txt_TransQty");
    txt_SPGravity=document.getElementById(PageGridCtrl+"txt_SPGravity");
    txt_GRNDetailID=document.getElementById(PageGridCtrl+"txt_GRNDetailID");
    txt_JobStatus=document.getElementById(PageGridCtrl+"txt_JobStatus");
    txt_JobDate=document.getElementById(PageGridCtrl+"txt_JobDate");
    txt_SerialNoType=document.getElementById(PageGridCtrl+"txt_SerialNoType");
    txt_Pack=document.getElementById(PageGridCtrl+"txt_Pack");
    txt_SerialNo=document.getElementById(PageGridCtrl+"txt_SerialNo");
    txt_RowNo = document.getElementById(PageGridCtrl+"txt_RowNo");
    txt_DelFlg=document.getElementById(PageGridCtrl+"txt_DelFlg");
    gv_ID=document.getElementById(PageGridCtrl+"GV_IdeaGrid");
      
    txtStageName = document.getElementById(PageGridCtrl + "txt_StageName_txtsearch");
    txtStageNameID = document.getElementById(PageGridCtrl + "txt_StageName_id");
    txtStageID = document.getElementById(PageGridCtrl + "txt_StageID");
    hidID=document.getElementById(pageCtrlBaseStr+"hidID");
}
    
function fnGridValidate()
{
    fnGetGridElements();
    fnElements();
    fnGridBtnCtrl(false, pageCtrlStr);
    
    var strerrmsg="";

    if(cboReceivedType.value!="2")
    {

    if(trimAll(txt_Barcode.value)=="" || trimAll(txt_Barcode.value)=="0" )
        strerrmsg = "Barcode\n";

    }

    if(trimAll(txt_JobNo_id.value)=="")
        strerrmsg += "JobNo\n";

    if(trimAll(txt_PartNumber.value)=="")
        strerrmsg += "PartNumber\n";
       
    if(trimAll(txt_Item.value)=="")
        strerrmsg += "Item Name\n";

    if(trimAll(txt_Qty.value)!="")
    if(trimAll(txt_Qty.value)==0)
        strerrmsg +="Qty should be greater than zero \n";
     
    if(trimAll(txt_Qty.value)=="")
        strerrmsg += "Qty\n";

    if(trimAll(txt_uom.value)=="")
        strerrmsg += "UOM\n";
        
    if(cboReceivedType.value=="2")
    {
        if(trimAll(txtStageID.value)=="0" || trimAll(txtStageID.value)=="" || trimAll(txtStageName.value) =="")
            strerrmsg+="Stage\n";
    }

    if(trimAll(cboReceivedType.value)=="-1")
    {
        strerrmsg +="Received Type \n";
    }
    else if(trimAll(cboReceivedType.value)=="1")
    {
        if(txt_SerialNoType.value =="1" || txt_SerialNoType.value =="2" )
        {
            if(trimAll(txt_SerialNo.value)=="")
                strerrmsg += "Serial No\n";
        }
    } 

    //        if(trimAll(txt_JobStatus.value)=="1")
    //         strerrmsg += "Job Completed, Finished Goods Receipt Not Allowed\n";
    //        else if(trimAll(txt_JobStatus.value) > 1)
    //        strerrmsg += "Job is Not Open, Contact System Administrator\n";

    if(strerrmsg!="")
    {
        alert("Enter Valid data for.\n"+strerrmsg);
        fnGridBtnCtrl(true, pageCtrlStr);
        return false;  
    }
}

function fnSelectItem(flag) {
    
    fnGetGridElements();

    if(flag==1)
    {
        var JobStatus = new Array();
        var strText = txt_JobNo_id.value;
        JobStatus = strText.split("/");
        if (JobStatus.length > 1) {
            txt_JobNo_id.value = JobStatus[0];
            txt_JobID.value = txt_JobNo_id.value;
            txt_JobStatus.value = JobStatus[1];
            txt_JobDate.value = JobStatus[2];
        }
        fnGetSinglePartnumber()
    } 
     
    if(flag==2)
    {
        if(trimAll(txt_JobNo_id.value)=="" || trimAll(txt_JobNo_id.value)=="0")
        {
            alert('Enter JobNo');
            return false;
        }
         
        var ItemCode = new Array();
        var strText = txt_PartNumber.value;
        var strParam="";
        
        if (txt_PartNumber_id.value != "") 
        {
            var BarCode = new Array();
            var strBCode=txt_PartNumber_id.value;
            BarCode = strBCode.split("&");
            if (BarCode.length > 1) {
                txt_PartNumber_id.value = BarCode[0];
                txt_Barcode.value = BarCode[1];
            }
        }
        else
        {
            txt_PartNumber_id.value="";
            txt_Barcode.value="";
        }
        
         
//             var JobDet = new Array();
//             JobDet = txt_Barcode.value.split("/");
        ItemCode=strText.split(",");
        txt_PartNumber.value=ItemCode[0];
        strParam = fnconcat("ItemCode",OleDbTypeVarChar,txt_PartNumber.value,1);
        var strjobdedid = txt_Barcode.value.split("/");
        if (strjobdedid.length > 1) {
            strParam += fnconcat("JobID", OleDbTypeInteger, strjobdedid[0], 1);
            strParam += fnconcat("JobDetailID", OleDbTypeInteger, strjobdedid[1], 1);
            strParam += fnconcat("FGNID", OleDbTypeInteger, hidID.value, 0);
            //        strParam += fnconcat("ReceivedType", OleDbTypeInteger, cboReceivedType.value, 0);
            //        strParam += fnconcat("JobDetailID",OleDbTypeInteger,txt_Barcode.value,0);
            fnCallWS("GoodsReceivedNoteService", strParam, "fn_GetItemData", "fn_RetItemDet")
        }
    }
         
    if(flag==3)
    {
        if(trimAll(txt_Barcode.value)=="" || trimAll(txt_Barcode.value)=="0" )
        {
            alert('Enter Barcode');
            return false;
        }

        //var BarCode = new Array();
        //var strText = txt_Barcode.value;

        var strParam="";

//        //BarCode = strText.split("/");
//        strParam = fnconcat("JobDetailID",OleDbTypeInteger, txt_Barcode.value,0);
//        //strParam += fnconcat("JobID",OleDbTypeInteger,BarCode[0],0);
        var BarCode ="";
        if (txt_Barcode.value != "") 
        {
            BarCode = txt_Barcode.value.split("/");
            if (BarCode.length > 1) {
                strParam = fnconcat("JobID", OleDbTypeInteger, BarCode[0], 1);
                strParam += fnconcat("JobDetailID", OleDbTypeInteger, BarCode[1], 0);

                fnCallWS("GoodsReceivedNoteService", strParam, "fnGetBarCodeDetails", "fn_RetBarCodeDet")
            }
         }
        
    }
         
    if(flag==4)
    {
        var UOMScale= new Array();
        var strtxt=txt_uom.value;
        UOMScale = strtxt.split(",");
        if(UOMScale.length>1)
        {
            txt_transuomid.value=txt_uom_id.value;
            txt_uom.value = UOMScale[0]; 
            txt_UOMScale.value = UOMScale[1];
            //txtQty.value=custRound(txtQty.value,txtUOMScale.value);
        }

        if(trimAll(txt_transuomid.value)== trimAll(txt_Baseuomid.value))
        {
             txt_TransQty.value=txt_Qty.value;
        }
        else
        {
//                if(trimAll(cboStockPoint.value)=="-1")
//                {
//                    txtuom.value="";
//                    txtuomid.value="" ;
//                    alert("Enter Stock Point Before you convert UOM")
//                    return false;
//                }
            if(trimAll(txt_SPGravity.value)=="0" || trimAll(txt_SPGravity.value)=="")
            {
                alert("This Item does not have Specify Gravity.\n Enter Specify Gravity in Item Master \n");
                return false;
            }

            if(trimAll(txt_transuomid.value)=="" || trimAll(txt_transuomid.value)=="0")
            alert("Enter Valid UOM");
            else
            {
                fnUomConversion(txt_Baseuomid.value, txt_transuomid.value,txt_Qty.value,0,txt_SPGravity.value,txt_BaseUomName.value, txt_uom.value,txt_Itemid.value,cbo_StockPoint.value,hidID.value,2,0,fnComConUOMDataresult);
            }
        }
    }
    if(flag==5)
    {
        if(trimAll(txt_JobNo_id.value)=="" || trimAll(txt_JobNo_id.value)=="0")
        {
            alert('Enter JobNo');
            return false;
        }
         
        var ItemCode = new Array();
        var strText = txt_Item.value;
        var strParam="";
        
        if (txt_Item_id.value != "") 
        {
            var BarCode = new Array();
            var strBCode=txt_Item_id.value;
            BarCode = strBCode.split("&");
            if (BarCode.length > 1) {
                txt_Item_id.value = BarCode[0];
                txt_Barcode.value = BarCode[1];
            }
        }
        else
        {
            txt_Item_id.value="";
            txt_Barcode.value="";
        }
        
         
//             var JobDet = new Array();
//             JobDet = txt_Barcode.value.split("/");
        ItemCode = strText.split(",");
        if (ItemCode.length > 1) {
            txt_Item.value = ItemCode[0];
            txt_PartNumber.value = ItemCode[1];
            strParam = fnconcat("ItemCode", OleDbTypeVarChar, txt_PartNumber.value, 1);
            var strjobdedid = txt_Barcode.value.split("/");
            strParam += fnconcat("JobID", OleDbTypeInteger, strjobdedid[0], 1);
            strParam += fnconcat("JobDetailID", OleDbTypeInteger, strjobdedid[1], 1);
            strParam += fnconcat("FGNID", OleDbTypeInteger, hidID.value, 0);
            //        strParam += fnconcat("ReceivedType", OleDbTypeInteger, cboReceivedType.value, 0);
            //        strParam += fnconcat("JobDetailID",OleDbTypeInteger,txt_Barcode.value,0);
            fnCallWS("GoodsReceivedNoteService", strParam, "fn_GetItemData", "fn_RetItemDet")
        }
    }
}

function fn_RetItemDet(result) {
    
    fnGetGridElements();
    fnElements();

    var strItemDet;
    var strItems;

    strItemDet=result;
    strItems=strItemDet.split("^");

    //txtHidJobID.value=txtBarCode_id.value;
    //txtJobNo.value=strItems[0];

    //txtPartNumber.value=strItems[0];
    txt_Item.value=strItems[1];
    txt_Itemid.value=strItems[2];
    txt_JobDetID.value=strItems[3];
    txt_Spec.value=strItems[4];
    txt_uom.value=strItems[5];
    txt_uom_id.value=strItems[11];
    txt_BaseUomName.value=strItems[6];
    txt_Baseuomid.value=strItems[7];
    txt_UOMScale.value=strItems[8];
    txt_SPGravity.value=strItems[9];
    txt_GRNDetailID.value=strItems[10];
    txt_transuomid.value=strItems[11];
    txt_Qty.value=strItems[14];
    txt_TransQty.value=strItems[15];
    txt_uom.disabled=true;

    txt_SerialNoType.value=strItems[12];
    
    if(txt_SerialNoType.value =="1" && cboReceivedType.value=="1")
    {
//        txt_Qty.value="1";
//        txt_TransQty.value="1";
        txt_Qty.value = custRound("1", txt_UOMScale.value);
        txt_TransQty.value = txt_Qty.value;
        txt_Qty.disabled=true;
    }
    else
    {
//        txt_Qty.value="";
        txt_Qty.disabled=false;
    }
    
    if(txt_SerialNoType.value =="2")
    {
        txt_Pack.value="1";
    }
    else
    {
       txt_Pack.value="0";
    }
    
    if(txt_SerialNoType.value =="1" || txt_SerialNoType.value =="2")
    {
        txt_SerialNo.value="";
        txt_SerialNo.disabled=false;
    }
    else if(txt_SerialNoType.value =="3")
    {
       txt_SerialNo.value=strItems[13];
       txt_SerialNo.disabled=true;
    }
    else
    {
       txt_SerialNo.value="";
       txt_SerialNo.disabled=true;
    }
    
    if(gv_ID==null)
        txt_RowNo.value = 1
    else if(gv_ID.rows.length==1)
        txt_RowNo.value = 1
    else if(gv_ID.rows.length>1)
        txt_RowNo.value = parseInt(gv_ID.rows[gv_ID.rows.length - 2].cells[24].innerText) + 1;
    
}
    
function fn_RetBarCodeDet(result)
{  
    //umai 27-jan-2015 
    fnGetGridElements();
    fnElements();
    var strItemDet;
    var strItems;

    strItemDet=result;
    strItems=strItemDet.split("^");

    if(trimAll(strItems[1])=="" || trimAll(strItems[1])==0) 
    {
        alert("Invalid BarCode");
        txt_Barcode.value="";
        txt_Barcode.focus();
        return false;
    }
    else if(trimAll(strItems[5])=="" || trimAll(strItems[5])==0) 
    {
        alert("Invalid BarCode");
        txt_Barcode.value="";
        txt_Barcode.focus();
        return false;
    }
    else if(trimAll(strItems[14])==0)
    {
        alert("Job Not Completed, Finished Goods Receipt Not Allowed");
        txt_Barcode.focus();
        return false;
    }
//    else if(trimAll(strItems[14])==1)
//    {
//        alert("Job Completed, Finished Goods Receipt Not Allowed");
//        txt_Barcode.focus();
//        return false;
//    }
    else if(trimAll(strItems[14])>1)
    {
        alert("Job is Not Open, contact System Administrator");
        txt_Barcode.focus();
        return false;
    }
    else 
    {
        if(fnCompareDt(txt_Date.value,strItems[15])==2)
        {
            alert("Voucher Date : " + txt_Date.value + " should be >= Job Date :" + strItems[15]);
            txt_Barcode.focus();
            return false;
        }
    }

    txt_JobNo.value=strItems[0];
    txt_JobNo_id.value=strItems[1];
    txt_JobID.value=strItems[1];
    txt_PartNumber.value=strItems[2];
    txt_PartNumber_id.value=strItems[4];
    txt_Item.value=strItems[3];
    txt_Itemid.value=strItems[4];
    txt_JobDetID.value=strItems[5];
    txt_Spec.value=strItems[6];
    txt_uom.value=strItems[7];
    txt_uom_id.value=strItems[12];
    txt_BaseUomName.value=strItems[8];
    txt_Baseuomid.value=strItems[9];
    txt_UOMScale.value=strItems[10];
    txt_SPGravity.value=strItems[11];
    txt_transuomid.value=strItems[12];
    txt_GRNDetailID.value=strItems[13];
    txt_JobStatus.value=strItems[14];
    txt_JobDate.value=strItems[15];
    txt_SerialNoType.value=strItems[16];
    txt_Qty.value=strItems[18];
    txt_TransQty.value=strItems[19];

    if(txt_SerialNoType.value =="1" && cboReceivedType.value=="1")
    {
        //txt_Qty.value="1";
        txt_Qty.value = custRound("1",txt_UOMScale.value);
        txt_TransQty.value = txt_Qty.value;
        txt_Qty.disabled=true;
    }
    else
    {
//        txt_Qty.value="";
        txt_Qty.disabled=false;
    }

    if(txt_SerialNoType.value =="2")
    {
        txt_Pack.value="1";
    }
    else
    {
        txt_Pack.value="0";
    }

    if(txt_SerialNoType.value =="1" || txt_SerialNoType.value =="2")
    {
        txt_SerialNo.value="";
        txt_SerialNo.disabled=false;
    }
    else if(txt_SerialNoType.value =="3")
    {
        txt_SerialNo.value=strItems[17];
        txt_SerialNo.disabled=true;
    }
    else
    {
        txt_SerialNo.value="";
        txt_SerialNo.disabled=true;
    }

    txt_uom.disabled=true;

    if(gv_ID==null)
        txt_RowNo.value = 1
    else if(gv_ID.rows.length==1)
        txt_RowNo.value = 1
    else if(gv_ID.rows.length>1)
        txt_RowNo.value = parseInt[gv_ID.rows[gv_ID.rows.length-2].cells[24].innerText]+1;
}

    
function fnvalidatepartnumber(flag)
{
    fnElements();
    fnGetGridElements();

    if(flag==1)
    {
        if(trimAll(txt_JobNo_id.value)=="" || trimAll(txt_JobNo_id.value)=="0")
        {
            alert('Enter JobNo');
            return false;
        }

//        txt_Param = document.getElementById(PageGridCtrl+"txt_JobNo_webfnparam");
//        txt_Param.value=",'" + txt_Date.value + "'";
        
        txt_Param = document.getElementById(PageGridCtrl+"txt_PartNumber_webfnparam");
        txt_Param.value = ",'" + txt_JobID.value + "','" + hidID.value + "','" + cboReceivedType.value + "'";
        return true;
    } 

    if(flag==2)
    {
        var strErrMsg="";
        if(trimAll(txt_Date.value)=="")
        {
            strErrMsg = "Voucher Date \n";
        }

        if(strErrMsg!="")
        {
            alert("Enter valid data for.\n"+strErrMsg);
            return false;
        }

        txt_Param = document.getElementById(PageGridCtrl+"txt_JobNo_webfnparam");
        txt_Param.value = ",'" + txt_Date.value + "','" + cboReceivedType.value + "'";

    } 
        if(flag==3)
    {
        if(trimAll(txt_JobNo_id.value)=="" || trimAll(txt_JobNo_id.value)=="0")
        {
            alert('Enter JobNo');
            return false;
        }

//        txt_Param = document.getElementById(PageGridCtrl+"txt_JobNo_webfnparam");
//        txt_Param.value=",'" + txt_Date.value + "'";
        
        txt_Param = document.getElementById(PageGridCtrl+"txt_Item_webfnparam");
        txt_Param.value = ",'" + txt_JobID.value + "','" + hidID.value + "','" + cboReceivedType.value + "'";
        return true;
    }      
}

function fnValidateUOM()
{
    fnGetGridElements();

    txt_Param = document.getElementById(PageGridCtrl+"txt_uom_webfnparam");
    txt_Param.value=",'" + txt_Itemid.value + "'"
    return true;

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
            if(trimAll(txt_transuomid.value)!="")
            {
                txt_TransQty.value = stritems[0];
            }
            else
            {
                alert("Select Uom");
            }
        }   
    }
    else
    {
        txt_transuomid.value="";
        txt_TransQty.value="";
    }
}
    
function fnChange(flag)
{
    var strerrmsg="";
    fnGetGridElements();
    fnElements();
    //var txtUOMScale = document.getElementById(PageGridCtrl+"txt_UOMScale");

    if(flag=="1")
    {
        if(trimAll(txt_Qty.value)==0)
            strerrmsg ="Qty should be greater than zero \n";

        if(fnIsValidNumber(txt_Qty.value)==false)
            txt_Qty.value="";

        if(trimAll(txt_Qty.value)=="") 
            strerrmsg +="Qty \n";
    }

    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        txt_Qty.focus();
        return false;
    }
    if(strerrmsg=="")
    {
        if(trimAll(txt_transuomid.value)== trimAll(txt_Baseuomid.value))
        {
            txt_Qty.value=custRound(txt_Qty.value,txt_UOMScale.value);
            txt_TransQty.value=txt_Qty.value;
            fnreplacezero(txt_TransQty);
            fnreplacezero(txt_Qty);
        }
        else
        {
            if(trimAll(cbo_StockPoint.value)=="-1")
            {
            //                    txt_uom.value="";
            //                    txt_uom_id.value="";
                alert("Enter Stock Point Before you convert UOM")
                return false;
            }
        
            if(trimAll(txt_SPGravity.value)=="0" || trimAll(txt_SPGravity.value)=="")
            {
                alert("This Item does not have Specify Gravity.\n Enter Specify Gravity in Item Master \n");
                return false;
            }

            if(trimAll(txt_transuomid.value)=="" || trimAll(txt_transuomid.value)=="0")
            {
                alert("Enter Valid UOM");
                return false;
            }
            else
            {
                //fnUomConversion(txtBaseUOMid.value, txt_transuomid.value,txtQty.value,txtRate.value,txt_SPGravity.value,txtBaseUOM.value, txtuom.value,txtItemId.value,cboStockPoint.value,hid_QNo.value,2,0,fnComConUOMDataresult);
                fnUomConversion(txt_Baseuomid.value, txt_transuomid.value,txt_Qty.value,0,txt_SPGravity.value,txt_BaseUomName.value, txt_uom.value,txt_Itemid.value,cbo_StockPoint.value,hidID.value,2,0,fnComConUOMDataresult);
            }

        }
    }
}

function fnGetSinglePartnumber() {
    
    fnGetGridElements();
    GoodsReceivedNoteService.GetItemData(txt_PartNumber.value, txt_JobID.value, hidID.value, cboReceivedType.value,fnPartnumberSingle)
}

function fnPartnumberSingle(result) {
    
    var stritemdet = result;
    
    if (stritemdet != "")
    {    var stritems = stritemdet.split("~");
        if(stritems.length ==1)
        {
            var strItems1 = stritems[0].split("$");
            txt_PartNumber.value=strItems1[0];
            txt_PartNumber_id.value=strItems1[1];
            fnSelectItem(2);
        }
    }
    else
    {
        txt_PartNumber.value="";
        txt_PartNumber_id.value="";
        fnSelectItem(2);
    }
}


function fnStageSelectItem()
{
    fnGetGridElements();
    fnElements();
 
    var strData = txtStageName.value.split(",");
    txtStageName.value = strData[0];
    txtStageID.value = txtStageNameID.value;
    
}


function fnValidateStage() {

    fnGetGridElements();
    fnElements();
    var strerrmsg="";
    if(trimAll(txt_JobNo_id.value)=="")
        strerrmsg += "JobNo\n";
        
    if(trimAll(txt_PartNumber.value)=="")
        strerrmsg += "PartNumber\n";
    
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
    {
        txt_Param = document.getElementById(PageGridCtrl+"txt_StageName_webfnparam");
        txt_Param.value=",'" + txt_JobID.value + "','" + txt_JobDetID.value + "'"
        return true;
    }
      
}