// JScript File

  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_";
  var usrctrlSItemName;
  var usrctrlSItemId;
  var hidSrcName;
  var hidSrcId;
  var usrctrlInchargeId;
  var usrctrlIncharge;
  
  var hidInchargeId;
  var hidInchargeName;
  var HidDesName;
  var HidDesId;
  var usrctrlDItemName;
  var usrctrlDItemId;
  var txtDateFrom;
  var txtDateTo;
  
  function fnElements()
  {
     usrctrlSItemName=document.getElementById(pageCtrlBaseStr+"usrctrlSItemName_txtsearch");
     usrctrlSItemId=document.getElementById(pageCtrlBaseStr+"usrctrlSItemName_id");
     hidSrcName=document.getElementById(pageCtrlBaseStr+"hidSrcName");
     hidSrcId=document.getElementById(pageCtrlBaseStr+"hidSrcId");
     usrctrlIncharge=document.getElementById(pageCtrlBaseStr+"usrctrlIncharge_txtsearch");
     usrctrlInchargeId=document.getElementById(pageCtrlBaseStr+"usrctrlIncharge_id");
     hidInchargeId=document.getElementById(pageCtrlBaseStr+"hidInchargeId");
     hidInchargeName=document.getElementById(pageCtrlBaseStr+"hidInchargeName");
     HidDesName=document.getElementById(pageCtrlBaseStr+"HidDesName");
     HidDesId=document.getElementById(pageCtrlBaseStr+"HidDesId");
     usrctrlDItemName=document.getElementById(pageCtrlBaseStr+"usrctrlDItemName_txtsearch");
     usrctrlDItemId=document.getElementById(pageCtrlBaseStr+"usrctrlDItemName_id");
     txtDateFrom=document.getElementById(pageCtrlBaseStr+"txtDateFrom");
     txtDateTo=document.getElementById(pageCtrlBaseStr+"txtDateTo");
  }
  
  function fnItemSelectedsrc()
  {
    fnElements();
    var strItem;
    var ItemPartNumber =new Array();
    strItem = usrctrlSItemName.value;
    ItemPartNumber=strItem.split(",");
    usrctrlSItemName.value = ItemPartNumber[0];
    hidSrcName.value=ItemPartNumber[0];
    hidSrcId.value=usrctrlSItemId.value;
  }
  
  function fnIncharge()
  {
    fnElements();
    var strIncharge;
   // var Incharge =new Array();
    strIncharge = usrctrlIncharge.value;
//    Incharge=strItem.split(",");
    usrctrlIncharge.value = strIncharge;
    hidInchargeName.value=strIncharge;
    hidInchargeId.value=usrctrlInchargeId.value;
  }
  
    function fnItemSelectedDes()
  {   
 
    fnElements();
    var strDesItem;
    var ItemDesPartNumber =new Array();
    strDesItem = usrctrlDItemName.value;
    ItemDesPartNumber=strDesItem.split(",");
    usrctrlDItemName.value = ItemDesPartNumber[0];
    HidDesName.value=ItemDesPartNumber[0];
    HidDesId.value=usrctrlDItemId.value;
  }
  
   function fnPartNumberValidate()
        {
            fnElements();
            txt_ParamPart=document.getElementById(pageCtrlBaseStr+"usrctrlSItemName_webfnparam");
            if(trimAll(txt_ParamPart.value)=="")
            if(trimAll(usrctrlSItemName.value)=="")
            {
                hidSrcName.value="";
                hidSrcId.value="";
                //hidItemID.value="";
                usrctrlSItemName.value="";
                usrctrlDItemId.value="";
                //usrctrlItemid.value="";
                //txt_ItemList=document.getElementById(pageCtrlBaseStr+"usrctrlItem_lstitems");
                               
            }   
                
        }
  
  function fnPartNumberDS()
  {
            fnElements();
            txt_DesParamPart=document.getElementById(pageCtrlBaseStr+"usrctrlDItemName_webfnparam");
            if(trimAll(txt_DesParamPart.value)=="")
            if(trimAll(usrctrlDItemName.value)=="")
            {
                HidDesName.value="";
                HidDesId.value="";
                usrctrlDItemName.value="";
                usrctrlDItemId.value="";
                                             
            }   
  }
  
  function fnInchargeValid()
  {
            fnElements();
            txt_InchargeName=document.getElementById(pageCtrlBaseStr+"usrctrlIncharge_webfnparam");
            if(trimAll(txt_InchargeName.value)=="")
            if(trimAll(usrctrlIncharge.value)=="")
            {
                hidInchargeId.value="";
                hidInchargeName.value="";
                usrctrlIncharge.value="";
                usrctrlInchargeId.value="";                               
            }   
  }
  

  function fnDtValidate() 
{
  fnElements();
 
     var strErrMsg;
     var strErrdt;
     strErrMsg="";
     
 
       if(trimAll(txtDateFrom.value)!="" && trimAll(txtDateTo.value)!="" ) 
        if(fnCompareDt(txtDateFrom.value,txtDateTo.value)==1)
            strErrMsg+="From date should be less than or equal to To Date\n";
        else
        {
            var strErrdt=fnChkFinDate(txtDateFrom.value,"From");
            if(strErrdt!="1")
                strErrMsg += strErrdt; 
                
            var strErrdt=fnChkFinDate(txtDateTo.value,"To");
            if(strErrdt!="1")
                strErrMsg +=strErrdt;
        }
  
     if (strErrMsg!="")
     {
      alert("Validation\n" + strErrMsg);
      return false;
     }
      return true;

}