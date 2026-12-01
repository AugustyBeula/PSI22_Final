// JScript File
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_";
  
  var usrctrlPartNumber;
  var txtItem;
  var chkDetail;
  var hidPartNumber;
  var hidItem;
  var hidItemID;
  var hidInchargeID;
  var hidIncharge;
  var hidCustomer;
  var usrctrlCust;



function fnElements()
{
     usrctrlPartNumber=document.getElementById(pageCtrlBaseStr+"usrctrlPartNumber_txtsearch");
     txtItem=document.getElementById(pageCtrlBaseStr+"txtItem");
     chkDetail=document.getElementById(pageCtrlBaseStr+"chkReportType");
     hidPartNumber=document.getElementById(pageCtrlBaseStr+"hidPartNumber");
     hidItem=document.getElementById(pageCtrlBaseStr+"hidItem");
     hidItemID=document.getElementById(pageCtrlBaseStr+"hidItemID");
     hidCustomer=document.getElementById(pageCtrlBaseStr+"hidCustomer");
     usrctrlCust=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
    
}
function fnPartNumberValidate()
{
    fnElements();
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
function fnCustomerValidate()
{
    fnElements();
    txtCustParm =document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_webfnparam");
    if(trimAll(txtCustParm.value)=="")
    if(trimAll(usrctrlCust.value)=="")
    {
        hidCustomer.value="";
    }   
                
}
 
function fnchkDetail()
{
     fnElements();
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
    fnElements();
    var ItemPartNumber =new Array();
    var strSplitTxt=usrctrlPartNumber.value;
    ItemPartNumber=strSplitTxt.split(",");
    usrctrlPartNumber.value = ItemPartNumber[0];
    txtItem.value = ItemPartNumber[1];
    hidPartNumber.value = ItemPartNumber[0];
    hidItem.value =ItemPartNumber[1];
    hidItemID.value=usrctrlPartNumberid.value;
}

function fnCustSelected()
{
 fnElements();
 hidCustomer.value = usrctrlCust.value;
}