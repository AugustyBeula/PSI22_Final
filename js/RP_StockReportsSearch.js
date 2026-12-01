// JScript File
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_";
  
  var usrctrlPartNumber;
  var usrctrlIncharge;
  var txtItem;
  var chkDetail;
  var hidPartNumber;
  var hidItem;
  var hidItemID;
  var hidInchargeID;
  var hidIncharge;





function fnReportElements()
{
     usrctrlPartNumber=document.getElementById(pageCtrlBaseStr+"usrctrlPartNumber_txtsearch");
     usrctrlIncharge=document.getElementById(ctrlstr+"usrctrlIncharge_txtsearch");
     txtItem=document.getElementById(pageCtrlBaseStr+"txtItem");
     chkDetail=document.getElementById(pageCtrlBaseStr+"chkDetailed");
     hidPartNumber=document.getElementById(pageCtrlBaseStr+"hidPartNumber");
     hidIncharge=document.getElementById(pageCtrlBaseStr+"hidIncharge");
     hidInchargeID=document.getElementById(pageCtrlBaseStr+"hidInchargeID");
     hidItem=document.getElementById(pageCtrlBaseStr+"hiditem");
     hidItemID = document.getElementById(pageCtrlBaseStr + "hidItemId");

     txtVnoFrom = document.getElementById(pageCtrlBaseStr + "txtVNOFrom");
     txtVnoTo = document.getElementById(pageCtrlBaseStr + "txtVNOTo");
     txtDtFrom = document.getElementById(pageCtrlBaseStr + "txtDateFrom");
     txtDtTo = document.getElementById(pageCtrlBaseStr + "txtDateTo");
     cboStockFrom = document.getElementById(pageCtrlBaseStr + "cboSPFrom");
     cboStockTo = document.getElementById(pageCtrlBaseStr + "cboSPTo");
     hidCurrDt = document.getElementById(pageCtrlBaseStr + "hidCurrDt");

     
}
function fnPartNumberValidate()
{
    fnReportElements();
    txt_ParamPart=document.getElementById(pageCtrlBaseStr+"usrctrlPartNumber_webfnparam");
    if(trimAll(txt_ParamPart.value)=="")
    if(trimAll(usrctrlPartNumber.value)=="")
    {
        hidPartNumber.value="";
        hidItem.value="";
        hidItemID.value="";
        txtItem.value="";
    }   
                
}
 
function fnchkDetail()
{
     fnReportElements();
     if (chkDetail.checked == true)
     {
      usrctrlPartNumber.disabled=false
     }
     else
     {
      usrctrlPartNumber.value="";
      hidItem.value="";
      hidPartNumber.value ="";
      hidItemID.value="";
      txtItem.value="";
      usrctrlPartNumber.disabled=true;
     }
}
        
function fnItemselectedPartNumber()
{
    fnReportElements();
    var ItemPartNumber =new Array();
    var strSplitTxt=usrctrlPartNumber.value;
    ItemPartNumber=strSplitTxt.split(",");
    usrctrlPartNumber.value = ItemPartNumber[0];
    txtItem.value = ItemPartNumber[1];
    hidPartNumber.value = ItemPartNumber[0];
    hidItem.value =ItemPartNumber[1];
    hidItemID.value=usrctrlPartNumberid.value;
}

function fnInchargeVal()
{
   fnReportElements();
   txt_Param=document.getElementById(ctrlstr+"usrctrlIncharge_webfnparam");   
   if(trimAll(txt_Param.value)=="")
   if(trimAll(usrctrlIncharge.value)=="")
   {
        hidIncharge.value="";
        hidInchargeID.value="";
    }
}


function fnInchargeSelected()
{
 fnReportElements();
 hidIncharge.value = document.getElementById(ctrlstr+"usrctrlIncharge_txtsearch").value;
 hidInchargeID.value = document.getElementById(ctrlstr+"usrctrlIncharge_id").value;
}


function fnvalidate() {
    
    fnReportElements();
    
    var strErrMsg;
    var strErrdt;
    hidCurrDt=document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hidCurrDt")
    
    strErrMsg = "";
    // if (txtVnoFrom.value =="" && txtVnoTo.value !="")
    // strErrMsg  = strErrMsg + "V.No From \n"

    if (parseFloat(txtVnoFrom.value) > parseFloat(txtVnoTo.value))
        strErrMsg = strErrMsg + "V.No From should be less than or equal to V.no To \n"


    if (trimAll(txtDtFrom.value) != "" && trimAll(txtDtTo.value) != "")
        if (fnCompareDt(txtDtFrom.value, txtDtTo.value) == 1)
            strErrMsg += "From date should be less than or equal to To Date\n";
            //else if (fnCompareDt(txtDtTo.value,hidCurrDt.value)== 1)
            //   strErrMsg += "To date should be less than or equal to Current Date\n";
        else {
            var strErrdt = fnChkFinDate(txtDtFrom.value, "From");
            if (strErrdt != "1")
                strErrMsg += strErrdt;

            var strErrdt = fnChkFinDate(txtDtTo.value, "To");
            if (strErrdt != "1")
                strErrMsg += strErrdt;
        }

    if (trimAll(txtDtFrom.value) != "") {
        if (fnCompareDt(txtDtFrom.value, hidCurrDt.value) == 1)
            strErrMsg += "From date should be less than or equal to Current Date\n";
    }

    if (trimAll(txtDtTo.value) != "") {
        if (fnCompareDt(txtDtTo.value, hidCurrDt.value) == 1)
            strErrMsg += "To date should be less than or equal to Current Date\n";
    }

    if (cboStockFrom.value != "-1" && cboStockTo.value != "-1")
        if (cboStockFrom.value == cboStockTo.value)
            strErrMsg += "Use Different StockPoints"

    if (strErrMsg != "") {
        alert("Validation\n" + strErrMsg);
        return false;
    }
    return true;
}