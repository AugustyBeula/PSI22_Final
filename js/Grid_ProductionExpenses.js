var masterctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var pageCtrlStr = masterctrl + "_" + contentholder + "_" + "THIRDLEVEL" + "_" + "SECONDLEVEL" + "_";
var pageCtrlBaseStr = masterctrl + "_" + contentholder + "_";
var ctrlBasestrDollar = masterctrl + "$" + contentholder + "$";
var ctrlBasestr = masterctrl + "_" + contentholder + "_";
var GridCtrlStr = masterctrl + "_" + contentholder + "_" + "THIRDLEVEL" + "_";
var PageGridCtrl = masterctrl + "_" + contentholder + "_" + "THIRDLEVEL" + "_" + "SECONDLEVEL" + "_" + "GV_IdeaGrid_ctl01" + "_";

var txt_JobNo;
var txt_JobID;
var txt_ProductionOExpensesName;
var txt_ProductionOExpensesid;
var txt_PExpensesDetailID;
var txt_ProductionOExpensesNameID;
var txt_Amount;
var DDL_IsVat;
var DDL_IsVatID;
var txt_TaxPercent;
var txt_TaxID;
var txt_TaxAmount;
var txt_TotalAmount;
var txt_DelFlg;
var txt_JobItem;
var txt_JobItemId;
var txt_JobItem_Id;
var txt_Stage;
var txt_Stage_Id;
var txtStageId;

function fnGetGridElements() {
    txt_JobNo = document.getElementById(PageGridCtrl + "txt_JobNo_txtsearch");
    txt_JobNoID = document.getElementById(PageGridCtrl + "txt_JobNo_id");
    txt_JobID = document.getElementById(PageGridCtrl + "txt_JobID");
    txt_ProductionOExpensesName = document.getElementById(PageGridCtrl + "txt_ProductionOExpensesName_txtsearch");
    txt_ProductionOExpensesNameID = document.getElementById(PageGridCtrl + "txt_ProductionOExpensesName_id");
    txt_ProductionOExpensesid = document.getElementById(PageGridCtrl + "txt_ProductionOExpensesid");
    txt_PExpensesDetailID = document.getElementById(PageGridCtrl + "txt_PExpensesDetailID");
    txt_Amount = document.getElementById(PageGridCtrl + "txt_Amount");
    DDL_IsVat = document.getElementById(PageGridCtrl + "DDL_IsVat_txtsearch");
    DDL_IsVatID = document.getElementById(PageGridCtrl + "DDL_IsVat_id");
    txt_TaxPercent = document.getElementById(PageGridCtrl + "txt_TaxPercent");
    txt_TaxID = document.getElementById(PageGridCtrl + "txt_TaxID");
    txt_TaxAmount = document.getElementById(PageGridCtrl + "txt_TaxAmount");
    txt_TotalAmount = document.getElementById(PageGridCtrl + "txt_TotalAmount");
    txt_DelFlg = document.getElementById(PageGridCtrl + "txt_DelFlg");
    txt_JobItem = document.getElementById(PageGridCtrl + "txt_JobItem_txtsearch");
    txt_JobItem_Id = document.getElementById(PageGridCtrl + "txt_JobItem_id");
    txt_JobItemId = document.getElementById(PageGridCtrl + "txt_JobItemID");
    txt_Stage =document.getElementById(PageGridCtrl + "txt_Stage_txtsearch");
    txt_Stage_Id = document.getElementById(PageGridCtrl + "txt_Stage_id");
    txtStageId = document.getElementById(PageGridCtrl + "txt_StageID");
}

function fnGridValidate() {
    var strerrmsg = "";
    var grdSerialNo = document.getElementById(ctrlBasestr + "grdSerialNo");
    fnGetGridElements();
    fnGridBtnCtrl(false, pageCtrlStr);

    if (trimAll(txt_JobID.value) == "") {
        strerrmsg += "Job No \n";
    }
    if (trimAll(txt_ProductionOExpensesNameID.value) == "") {
        strerrmsg += "Production Expenses\n";
    }
    if (trimAll(txt_Amount.value) == "") {
        strerrmsg += "Amount \n";
    }
    if (trimAll(DDL_IsVatID.value) == "") {
        strerrmsg += "Tax \n";
    }
    if(trimAll(txt_JobItem_Id.value)=="")
    {
       strerrmsg += "Job Item \n";
    }
    if(trimAll(txt_Stage_Id.value) == "")
    {
      strerrmsg += "Stage \n";
    }

    if (strerrmsg != "") {
        alert("Enter Valid Data for \n" + strerrmsg);
        fnGridBtnCtrl(true, pageCtrlStr);
        return false;
    }
    else
        return true;
}


function fnvalidateJobnumber() {
    fnElements();
    fnGetGridElements();
    txtjobParam = document.getElementById(PageGridCtrl + "txt_JobNo_webfnparam");
    txtjobParam.value = ",'" + txtDate.value + "'";
}

function fnclearJobCtrl() {
    fnGetGridElements();
}

function fnclearOtherCtrl() {
    fnGetGridElements();
}

function fnSelectJob() {
    
    fnGetGridElements();
//    var Jobcode = new Array();
//    var strSplit = txt_JobNoID.value;
//    Jobcode = strSplit.split(",");
    txt_JobID.value = txt_JobNoID.value;
    txt_JobItem.value="";
    txt_JobItemId.value ="";
    txt_Stage.value="";
    txtStageId.value="";
}

function fnvalidateJobItems()
{
    
   fnElements();
   fnGetGridElements();
   txtjobItemParm = document.getElementById(PageGridCtrl + "txt_JobItem_webfnparam");
   txtjobItemParm.value = ","+txt_JobID.value;
}
function fnSelectJobItem()
{
    
 fnGetGridElements();
 txt_JobItemId.value = txt_JobItem_Id.value;
}
function fnSelectStage()
{
    
 fnGetGridElements();
 txtStageId.value = txt_Stage_Id.value;
}
function fnvalidateStage()
{
  fnElements();
  fnGetGridElements();
  txtjobStageParam = document.getElementById(PageGridCtrl + "txt_Stage_webfnparam");
  txtjobStageParam.value = ","+txt_JobID.value+","+txt_JobItem_Id.value;
}
function fnSelectOther() {
    fnGetGridElements();
    txt_ProductionOExpensesid.value = txt_ProductionOExpensesNameID.value;
}

function fnSelectTax() {
    
    fnGetGridElements();
    var Taxcode = new Array();
    var strSplit = DDL_IsVat.value;

    Taxcode = strSplit.split(",");
    if (Taxcode.length > 1) {
        DDL_IsVat.value = Taxcode[0];
        txt_TaxPercent.value = Taxcode[1];
        txt_TaxID.value = DDL_IsVatID.value;
        if (txt_Amount.value != "") {
            if (txt_TaxPercent.value != "") {
                txt_Amount.value = custRound(txt_Amount.value, RatePrecision);
                txt_TaxAmount.value = ((parseFloat(txt_Amount.value) * parseFloat(txt_TaxPercent.value)) / 100);
                txt_TaxAmount.value = custRound(txt_TaxAmount.value, RatePrecision);
                txt_TotalAmount.value = (parseFloat(txt_Amount.value) + parseFloat(txt_TaxAmount.value));
                txt_TotalAmount.value = custRound(txt_TotalAmount.value, RatePrecision);
            }
            else {
                txt_TaxAmount.value = "0";
                txt_TaxAmount.value = "0";
                txt_TotalAmount.value = "0";
            }
        }
        else {
            txt_TaxAmount.value = "0";
            txt_TaxAmount.value = "0";
            txt_TotalAmount.value = "0";
        }
    }
    
}
function fnChange() {
    fnGetGridElements();
    if (txt_TaxPercent.value != "") {
        if (txt_Amount.value != "") {
            txt_Amount.value = custRound(txt_Amount.value, RatePrecision);
            txt_TaxAmount.value = ((parseFloat(txt_Amount.value) * parseFloat(txt_TaxPercent.value)) / 100);
            txt_TaxAmount.value = custRound(txt_TaxAmount.value, RatePrecision);
            txt_TotalAmount.value = (parseFloat(txt_Amount.value) + parseFloat(txt_TaxAmount.value));
            txt_TotalAmount.value = custRound(txt_TotalAmount.value, RatePrecision);
        }
        else {
            txt_TaxAmount.value = "0";
            txt_TaxAmount.value = "0";
            txt_TotalAmount.value = "0";
        }
    }
    else {
        txt_TaxAmount.value = "0";
        txt_TotalAmount.value = "0";
    }

}

function fnvalidateProdEx() {
    var strerrmsg="";
    fnGetGridElements();
    if (trimAll(txt_JobID.value) == "") {
        strerrmsg = "Job No \n";
    }
    if (strerrmsg != "") {
        alert("Enter Valid Data for \n" + strerrmsg);
        return false;
        txt_ProductionOExpensesName.value = "";
        txt_JobNo.focus();
    }
    else
        return true;
}