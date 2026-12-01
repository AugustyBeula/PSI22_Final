  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var usrctrlExec;
  var usrctrlExecid;
  var usrctrlCustID;
  var usrctrlCustName;
  var txtParam;
  var cboBranch;
  var cboOn;
  var PropertyGroup;
  var GVProperties;
  
  var hidExecutiveID;
  var hidExecName;
  var hidCustID;
  var hidCustName;  
  var cboType;
  var cboVS;
  var hidIsSuperVisor;
          
function fnElements()
{    
       usrctrlExec=document.getElementById(pageCtrlBaseStr+"usrctrlExec_txtsearch");
       usrctrlExecid=document.getElementById(pageCtrlBaseStr+"usrctrlExec_id");
       hidExecutiveID=document.getElementById(pageCtrlBaseStr+"hidExecutiveID");
       hidExecName=document.getElementById(pageCtrlBaseStr+"hidExecName");
       usrctrlCustName=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
       usrctrlCustID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
       hidCustID=document.getElementById(pageCtrlBaseStr+"hidCustID");
       hidCustName=document.getElementById(pageCtrlBaseStr+"hidCustName");
       cboBranch = document.getElementById(pageCtrlBaseStr+"cboBranch");
       cboOn = document.getElementById(pageCtrlBaseStr+"cboOn");
       PropertyGroup = document.getElementById(pageCtrlBaseStr+"GRID_cboPropertyGroup");
       GVProperties = document.getElementById(pageCtrlBaseStr+"GRID_GVProperties");
       cboType = document.getElementById(pageCtrlBaseStr+"cboType");
       cboVS = document.getElementById(pageCtrlBaseStr+"cboVS");
       hidIsSuperVisor = document.getElementById(pageCtrlBaseStr+"hidIsSuperVisor");
       txtQualifier = document.getElementById(pageCtrlBaseStr + "txtQualifier");
}
                    
function fnBrExecutiveSelected()
{
    fnElements();           
    hidExecutiveID.value =usrctrlExecid.value;
    hidExecName.value =usrctrlExec.value; 
    txt_Param=document.getElementById(pageCtrlBaseStr+"usrctrlExec_webfnparam");
    cboBranch=document.getElementById(pageCtrlBaseStr+"cboBranch");
    if (cboBranch.value=="-1")
    {
        txt_Param.value=",'"+"0'";
    }
    else
    {
       txt_Param.value=",'" +cboBranch.value + "'"; 
    }
}  

function fnBrCustomerSelected()
{
    fnElements();           
    hidCustID.value =usrctrlCustID.value;
    hidCustName.value =usrctrlCustName.value; 
    txt_Param=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_webfnparam");
    cboBranch=document.getElementById(pageCtrlBaseStr+"cboBranch");
    if (cboBranch.value=="-1")
    {
        txt_Param.value=",'"+"0'";
    }
    else
    {
       txt_Param.value=",'" + cboBranch.value + "'"; 
    }
}  

function fnbrchange()
{
    fnElements();
    hidExecutiveID.value ="";
    hidExecName.value ="";
    usrctrlExec.value="";
    hidCustID.value ="";
    hidCustName.value ="";
    usrctrlCustName.value="";
}

function OnGroupByChange()
{
   fnElements();
   var frmElements;
   
   if (hidIsSuperVisor.value == "1")
        cboBranch.disabled = false;
   else
        cboBranch.disabled = true;
   
   usrctrlCustName.disabled = false;
   usrctrlExec.disabled = false;
   usrctrlCustName.className = "colour_white";
   usrctrlExec.className="colour_white";
   PropertyGroup.disabled = false;
      
   if(cboOn.value > 0 || cboOn.value == "-1" || cboOn.value == "-3" || cboOn.value == "-8")
   {
     cboVS.disabled = false;
     //cboType.disabled = false;
   }
   else
   {
     cboVS.value  ="-1";
     cboVS.disabled = true;
     /*
     cboType.value = "-1";
     cboType.disabled = true;
     txtQualifier.disabled = true;
     txtQualifier.value="";
     txtQualifier.style.backgroundColor = "#C0C0C0";
   */
   }
   
   if((PropertyGroup.value > 0 || PropertyGroup.value == "-8") && GVProperties != null)
   {
     GVProperties.style.display="";
   }
   
   if (cboOn.value == "-1")  //Branch
   {
      if (hidIsSuperVisor.value == "1")
      {
         cboBranch.value = "-1";      
         cboBranch.disabled =true;
      }
   }
   else if(cboOn.value == "-2") //Customer
   {
      usrctrlCustName.disabled = true;
      usrctrlCustName.value ="";
      usrctrlCustName.className = "colour_grey";
   }
   else if(cboOn.value == "-3") //Executive
   {
      usrctrlExec.disabled = true;
      usrctrlExec.value ="";
      usrctrlExec.className="colour_grey";
   }
   else if(cboOn.value == "-8" || cboOn.value >0 ) //Executive
   {
        //postBackHiddenField(pageCtrlBaseStr+"Hid_postbackOn");
       if( GVProperties != null)
           GVProperties.style.display="none";
           
       PropertyGroup.value = "-1";
       PropertyGroup.disabled = true;
      
       /*
         frmElements = document.aspnetForm.elements;
         for (i=0; i< frmElements.length; i++) 
          {
            var element = frmElements[i];
            if(element.id.indexOf("usrProperty_GVProperties")!="-1")
             {
                 if(element.id.indexOf("propertyvalue")!="-1")
                  {
                    element.disabled=true;
                    element.className = "colour_grey";
                  }
             }
          }
        */  
   }
}

function fnSelected_Executive()
{
  fnElements();
  
  hidExecutiveID.value = usrctrlExecid.value;
  hidExecName.value = usrctrlExec.value;
}

function fnSelected_Customer()
{
  fnElements();
  
  hidCustID.value = usrctrlCustID.value;
  hidCustName.value = usrctrlCustName.value;
}

function fnValidate()
{
 fnElements();
 var strErrMsg="";

 if (fnFromToDateCompare()==false)
   return false;

 if (txtQualifier.value !="")
 {
     if(fnIsValidNumber(txtQualifier.value)==false)
        strErrMsg="\nInvalid Qualifier";
     else if(parseFloat(txtQualifier.value)>100)
     {
        strErrMsg="\nQualifier must be <=100";
     }
 }

 //if (cboVS.value != "-1")
 // {
    if (cboType.value =="-1")
    {
       strErrMsg += "\nData";
    }
  //}
  
 if(strErrMsg!="")
 {
   alert("Enter valid data for " + strErrMsg);
   return false;
 }
 
  return true;
}

function cboVS_Click()
{
  fnElements();
/*
  if (cboVS.value == "-1")
  {
    cboType.value = "-1";
    txtQualifier.disabled = true;
    txtQualifier.value = "";
    txtQualifier.style.backgroundColor = "#C0C0C0";
    cboType.disabled = true;
  }
  else
  {
    cboType.disabled = false;
    txtQualifier.disabled = false;
    txtQualifier.style.backgroundColor = "#FFFFFF";
  }
*/
}