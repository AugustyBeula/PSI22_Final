// JScript File

var strerrmsg;
var transactionctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=transactionctrl +"_" + contentholder+"_";

var txtName;
var txt_Name;
var hidName;
var hidIncharge;
var hidItem;
var cboDeliveryTo;
var txtNameUsrCtrl;
var txtItem;
var cboReceivedFrom;
var hidPartNumber;
var usrctrlPartNumber;
var usrctrlPartNumberid;
var txt_Item;
var txt_ID;
var chkReportType;
var hidItemID;
var usrctrlIncharge;
var cbotype;
var txtadhocstkoutno;
var lbladhocstkoutno;


function fnElements()
{
    
    chkReportType = document.getElementById(ctrlstr + "chkReportType");
usrctrlPartNumber=document.getElementById(ctrlstr+"usrctrlPartNumber_txtsearch");
usrctrlPartNumberid=document.getElementById(ctrlstr+"usrctrlPartNumber_id");
usrctrlIncharge = document.getElementById(ctrlstr + "usrctrlIncharge_txtsearch");
txt_Name = document.getElementById(ctrlstr + "usrctrlName_txtsearch");
hidName = document.getElementById(ctrlstr + "hidName");
hidIncharge = document.getElementById(ctrlstr + "hidIncharge");
hidItem = document.getElementById(ctrlstr + "hidItem");
hidPartNumber = document.getElementById(ctrlstr + "hidPartNumber");
txtName = document.getElementById(ctrlstr + "txtName");
txtItem = document.getElementById(ctrlstr+"txtItem");
txt_Item = document.getElementById(ctrlstr+"usrctrlItem_txtsearch");
txt_ID = document.getElementById(ctrlstr+"usrctrlItem_id");
txtNameUsrCtrl=document.getElementById(ctrlstr+"usrctrlName_txtsearch")
cboDeliveryTo=document.getElementById(ctrlstr+"cboDeliveryTo");
cboReceivedFrom = document.getElementById(ctrlstr+"cboReceivedFrom");
hidItemID = document.getElementById(ctrlstr + "hidItemId");
cbotype = document.getElementById(ctrlstr + "cbotype");
txtadhocstkoutno = document.getElementById(ctrlstr + "txtadhocstkoutno");
lbladhocstkoutno = document.getElementById(ctrlstr + "lbladhocstkoutno");
}

function fnFromToDateCompare()
{
    
fnElements();
    strerrmsg=""
    var hid_CurrDt=document.getElementById(ctrlstr+"hidCurrDt");
    var txt_Date=document.getElementById(ctrlstr+"txtDateFrom");     
    var txt_DateTo=document.getElementById(ctrlstr+"txtDateTo"); 
    var txt_Name=document.getElementById(ctrlstr+"txtName"); 
    var cbo_ReceivedFrom=document.getElementById(ctrlstr+"cboReceivedFrom"); 
    var txtInwNoFrom=document.getElementById(ctrlstr+"txtInwNoFrom");
    var txtInwNoTo=document.getElementById(ctrlstr+"txtInwNoTo"); 
    
    if (txtNameUsrCtrl != ""){
    if(txtNameUsrCtrl.value != hidName.value)
    strerrmsg="Name\n"
    }
    
    if (usrctrlIncharge.value != ""){      
    if (usrctrlIncharge.value != hidIncharge.value)
    strerrmsg=strerrmsg+"Incharge\n" 
    } 
    
    if(txt_Name.value!="")
    {
      if(cbo_ReceivedFrom.selectedIndex=="0")
      strerrmsg=strerrmsg+"Received From Details\n"
}

if (trimAll(txt_Date.value) != "" && trimAll(txt_DateTo.value) == "") {
    if (fnCompareDt(txt_Date.value, hid_CurrDt.value) == 1)
        strerrmsg = strerrmsg + "Date From should be Less than or equal to Current Date\n";

}


if (trimAll(txt_Date.value) == "" && trimAll(txt_DateTo.value) != "") {
    if (fnCompareDt(txt_DateTo.value, hid_CurrDt.value) == 1)
        strerrmsg = strerrmsg + "Date To should be Less than or equal to Current Date\n";
} 
    if(trimAll(txt_Date.value)!="" && trimAll(txt_DateTo.value)!="") 
    {
       if(fnCompareDt(txt_Date.value,hid_CurrDt.value)==1)
          strerrmsg=strerrmsg+"Date From should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_DateTo.value,hid_CurrDt.value)==1)
               strerrmsg=strerrmsg+"Date To should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_Date.value,txt_DateTo.value)==1)
               strerrmsg=strerrmsg+"Date From should be Greater than Date To\n";
          
    }  
    
    if(trimAll(txtInwNoFrom.value)!="" && trimAll(txtInwNoTo.value)!="")
     {
        if(parseInt(txtInwNoFrom.value)> parseInt(txtInwNoTo.value))
            strerrmsg= strerrmsg + "InwNo From should be Less than or equal to InwNo To\n"; 
     }
    
    
    if(strerrmsg!="")
    {
        alert("Enter valid dats for: \n"+strerrmsg);
        return false;
    }
    
    return true;
}


function fnFromToDateCompareValidatation()
{

    strerrmsg=""
    var hid_CurrDt=document.getElementById(ctrlstr+"hidCurrDt");
    var txt_Date=document.getElementById(ctrlstr+"txtDateFrom");     
    var txt_DateTo=document.getElementById(ctrlstr+"txtDateTo"); 
    var txt_Name=document.getElementById(ctrlstr+"txtName"); 
    var cbo_DeliveryTo=document.getElementById(ctrlstr+"cboDeliveryTo");
    var txtDCNoFrom=document.getElementById(ctrlstr+"txtDCNoFrom");
    var txtDCNoTo=document.getElementById(ctrlstr+"txtDCNoTo");  
           
    if (txtNameUsrCtrl != ""){
    if(txtNameUsrCtrl.value != hidName.value)
    strerrmsg="Name\n"
    }
    
    if (usrctrlIncharge.value != ""){      
    if (usrctrlIncharge.value != hidIncharge.value)
    strerrmsg=strerrmsg+"Incharge\n" 
    } 
    
    if(trimAll(txt_Date.value)!="" && trimAll(txt_DateTo.value)!="") 
    {
       if(fnCompareDt(txt_Date.value,hid_CurrDt.value)==1)
          strerrmsg=strerrmsg+"Date From should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_DateTo.value,hid_CurrDt.value)==1)
               strerrmsg=strerrmsg+"Date To should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_Date.value,txt_DateTo.value)==1)
               strerrmsg=strerrmsg+"Date From should be Greater than Date To\n";
          
    }  
    if(txt_Name.value!="")
    {
      if(cbo_DeliveryTo.selectedIndex=="0")
      strerrmsg="Delivery To Details\n"
    } 
    
    if(trimAll(txtDCNoFrom.value)!="" && trimAll(txtDCNoTo.value)!="")
     {
        if(parseInt(txtDCNoFrom.value)>parseInt(txtDCNoTo.value))
            strerrmsg= strerrmsg + "DCNo From should be Less than or equal to DCNo To\n"; 
     } 
        if (trimAll(txt_Date.value) != "" && trimAll(txt_DateTo.value) == "") {
    if (fnCompareDt(txt_Date.value, hid_CurrDt.value) == 1)
        strerrmsg = strerrmsg + "DC Date From should be Less than or equal to Current Date\n";

}


if (trimAll(txt_Date.value) == "" && trimAll(txt_DateTo.value) != "") {
    if (fnCompareDt(txt_DateTo.value, hid_CurrDt.value) == 1)
        strerrmsg = strerrmsg + "DC Date To should be Less than or equal to Current Date\n";
}
    
    if(strerrmsg!="")
    {
        alert("Enter valid dats for: \n"+strerrmsg);
        return false;
    }
    
    
    return true;
}
function fnSupplierselected()
{
    
     hidName.value = document.getElementById(ctrlstr+"usrctrlName_txtsearch").value;

     
}

  

function fndeliveryto()
{
   
  fnElements();
                    
  if(cboDeliveryTo.value==4)
  {
   txtName.style.display="table-cell";
   txtName.disabled=false;
   txtNameUsrCtrl.style.display="none";
  }
  else
  {
   txtName.style.display="none";
   txtNameUsrCtrl.style.display="table-cell";
  }
  txt_Name.value = "";
  txtName.value = "";
  hidName.value = "";
   
} 
 
function fnReceivedFrom()
{
    
  fnElements();
                    
  if(cboReceivedFrom.value==4)
  {
   txtName.style.display="table-cell";
   txtName.disabled=false;
   txtNameUsrCtrl.style.display="none";
  }
  else
  {
   txtName.style.display="none";
   txtNameUsrCtrl.style.display="table-cell";
  }
   txt_Name.value = "";
   txtName.value = "";
   hidName.value = "";
}



function fndeliverytoVal()
{
   fnElements();
   txt_Param=document.getElementById(ctrlstr+"usrctrlName_webfnparam");
   var arrParam =new Array();
   arrParam = txt_Param.value.split(",");
   var webParam;
   webParam = arrParam[0];
   
   if(trimAll(webParam)=="")
    if(trimAll(txtNameUsrCtrl.value)=="")
    {
        hidName.value="";
    }
       
   if(cboDeliveryTo.value=="4")
       {
        //   txt_Param.value="";
       }
     else
       {
        txt_Param.value="," + cboDeliveryTo.value;
       }
}  
function fnReceivedFromVal()
{
  fnElements();
   txt_Param=document.getElementById(ctrlstr+"usrctrlName_webfnparam");
   var arrParam =new Array();
   arrParam = txt_Param.value.split(",");
   var webParam;
   webParam = arrParam[0];
   if(trimAll(webParam)=="")
    if(trimAll(txtNameUsrCtrl.value)=="")
    {
        hidName.value="";
    }
    
   if(cboReceivedFrom.value=="4")
       {
        //   txt_Param.value="";
       }
     else
       {
        txt_Param.value="," + cboReceivedFrom.value;
       }
}  
function fnInchargeSelected()
{
 fnElements();
 hidIncharge.value = document.getElementById(ctrlstr+"usrctrlIncharge_txtsearch").value;
} 
function fnItemSelected()
{
  fnElements();
  hidItem.value = document.getElementById(ctrlstr+"usrctrlItem_txtsearch").value;
}
            
function fnItemValidate()
{
    fnElements();
    txtItemParam=document.getElementById(ctrlstr+"usrctrlItem_webfnparam");
    var arrParam =new Array();
    arrParam = txtItemParam.value.split(",");
    var webParam;
    webParam = arrParam[0];
   
    if(trimAll(webParam)=="")
    if(trimAll(txt_Item.value)=="")
    {
        hidItem.value="";
        txt_Item.value="";
        txt_ID.value="";
    }
    txtItemParam.value="," + "0"
       
        
}   
function fnOutItemValidate()
{
    fnElements();
    txtItemParam=document.getElementById(ctrlstr+"usrctrlItem_webfnparam");
    var arrParam =new Array();
    arrParam = txtItemParam.value.split(",");
    var webParam;
    webParam = arrParam[0];
    if(trimAll(webParam)=="")
    if(trimAll(txt_Item.value)=="")
    {
        hidItem.value="";
        txt_Item.value="";
        txt_ID.value="";
    }
    txtItemParam.value="," + "1"
       
        
}   


   
function fnInchargeVal()
{
   fnElements();
   txt_Param=document.getElementById(ctrlstr+"usrctrlIncharge_webfnparam");   
   if(trimAll(txt_Param.value)=="")
    if(trimAll(usrctrlIncharge.value)=="")
    {
        hidIncharge.value="";
    }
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

function fnAdHocchkDetail(flag)
{
     fnElements();
     if (chkReportType.checked == true)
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
  if (flag == 0)
  {   
     if (cboDeliveryTo.value != "4")
     {
      txtName.style.display = "none"; 
      txt_Name.style.display = "table-cell";
     }
     else
     {
      txtName.style.display = "table-cell";
      txt_Name.style.display = "none";
     }
  }
  else if (flag == 1)
  {
     if (cboReceivedFrom.value != "4")
     {
      txtName.style.display = "none"; 
      txt_Name.style.display = "table-cell";
     }
     else
     {
      txtName.style.display = "table-cell";
      txt_Name.style.display = "none";
     }
  }
  else
  {
  
  }
}
function fnchkDetail(flag)
{
    
 fnElements();
 if (chkReportType.checked == true)
 {
  txt_Item.disabled=false
 }
 else
 {
  txt_Item.value="";
  hidItem.value="";
  txt_Item.disabled=true;
 }
 
 if (flag == 0)
 {
   if (cboReceivedFrom.value != "4")
   {
      txtName.style.display = "none"; 
      txt_Name.style.display = "table-cell";
   }
   else
   {
      txtName.style.display = "table-cell";
      txt_Name.style.display = "none";
   }
 }
 else if (flag == 1) 
 {  
   if (cboDeliveryTo.value != "4")
   {
      txtName.style.display = "none"; 
      txt_Name.style.display = "table-cell";
   }
   else
   {
      txtName.style.display = "table-cell";
      txt_Name.style.display = "none";
   }
 }
 else
 {
 }
   
}      


function fnstkoutNo()
{
    fnElements();
    var pnladhocstkoutNo;
    var upnladhocstkoutNo;

    pnladhocstkoutNo = document.getElementById(ctrlstr + "pnladhocstkoutNo");
    upnladhocstkoutNo = document.getElementById(ctrlstr + "upnladhocstkoutNo");
    
if (cbotype.value==1)
{
    pnladhocstkoutNo.style.display = "table-cell";
}
else {
    txtadhocstkoutno.value = "";
    pnladhocstkoutNo.style.display = "none";
}
}

function fnstkInNo()
{
    fnElements();
    var pnladhocstkInNo;
    var upnladhocstkInNo;
    var txtadhocstkInno;

    pnladhocstkInNo = document.getElementById(ctrlstr + "pnladhocstkInNo");
    upnladhocstkInNo = document.getElementById(ctrlstr + "upnladhocstkInNo");
    txtadhocstkInno = document.getElementById(ctrlstr + "txtadhocstkInno");
    
if (cbotype.value==1)
{
    pnladhocstkInNo.style.display = "table-cell";
}
else {
    txtadhocstkInno.value = "";
    pnladhocstkInNo.style.display = "none";
}
}


//function fnValidate(event) {
//    var regex = new RegExp("^[0-9-!@#$%*?\\/]");
//    var key = String.fromCharCode(event.charCode ? event.which : event.charCode);
//    if (!regex.test(key)) {
//        //event.preventDefault();
//        event.preventdefault();
//        return false;
//        }
//        else
//        {
//        return true;
//    }
//}




//function fnValidate(event) {
//    var rgx = ("/^[0-9]*\.?[0-9]*$");
//     if (!rgx)
////    /^[0-9]*\.?[0-9]*$/;
//    return event.match(rgx);
//}

function NumSlash(textBox, textEvent) {
    var code = textEvent.which; // Netscape Method
    if (code == null) {
        //alert("Null code");
        code = textEvent.keyCode; //IE 4 Method
        // alert(code);
    }

    //alert("Got It data=" + code +" value="+textBox.value + chr(code));
    if ((code >= 47 && code <= 57) || (code == 8) || (code == 47)) {
        // textBox.value=textBox.value  + chr(code);
        return true;
    }
    else
        return false;
}   
 